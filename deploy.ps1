# ====================================
# 数据管理系统 - Windows Server 部署脚本
# ====================================
# 使用方法: 在服务器上以管理员身份运行 PowerShell，执行此脚本

$AppName = "DataManageApp"
$InstallPath = "C:\inetpub\$AppName"
$PublishPath = ".\publish"

Write-Host "========================================" -ForegroundColor Cyan
Write-Host "  数据管理系统 部署脚本" -ForegroundColor Cyan
Write-Host "========================================" -ForegroundColor Cyan
Write-Host ""

# 1. 发布项目
Write-Host "[1/4] 正在发布项目..." -ForegroundColor Yellow
dotnet publish -c Release -o $PublishPath
if ($LASTEXITCODE -ne 0) {
    Write-Host "发布失败！" -ForegroundColor Red
    exit 1
}
Write-Host "发布完成。" -ForegroundColor Green

# 2. 创建安装目录
Write-Host "[2/4] 正在创建安装目录..." -ForegroundColor Yellow
if (!(Test-Path $InstallPath)) {
    New-Item -ItemType Directory -Path $InstallPath -Force | Out-Null
}
Copy-Item -Path "$PublishPath\*" -Destination $InstallPath -Recurse -Force
Write-Host "文件已复制到 $InstallPath" -ForegroundColor Green

# 3. 配置防火墙（开放 5000 端口）
Write-Host "[3/4] 正在配置防火墙规则..." -ForegroundColor Yellow
$ruleName = "DataManageApp-5000"
$existingRule = Get-NetFirewallRule -DisplayName $ruleName -ErrorAction SilentlyContinue
if (!$existingRule) {
    New-NetFirewallRule -DisplayName $ruleName -Direction Inbound -Port 5000 -Protocol TCP -Action Allow | Out-Null
    Write-Host "防火墙规则已添加（TCP 5000）。" -ForegroundColor Green
} else {
    Write-Host "防火墙规则已存在，跳过。" -ForegroundColor Green
}

# 4. 注册为 Windows 服务（可选）
Write-Host "[4/4] 配置启动方式..." -ForegroundColor Yellow
Write-Host ""
Write-Host "部署完成！你可以用以下方式启动应用：" -ForegroundColor Cyan
Write-Host ""
Write-Host "  方式一：直接运行" -ForegroundColor White
Write-Host "    cd $InstallPath" -ForegroundColor Gray
Write-Host "    .\$AppName.exe --urls http://0.0.0.0:5000" -ForegroundColor Gray
Write-Host ""
Write-Host "  方式二：注册为 Windows 服务（开机自启）" -ForegroundColor White
Write-Host "    sc.exe create $AppName binPath= `"$InstallPath\$AppName.exe --urls http://0.0.0.0:5000`"" -ForegroundColor Gray
Write-Host "    sc.exe start $AppName" -ForegroundColor Gray
Write-Host ""
Write-Host "  访问地址: http://你的服务器IP:5000" -ForegroundColor White
Write-Host "  首次使用请访问: http://你的服务器IP:5000/admin/seed" -ForegroundColor Yellow
Write-Host "  创建默认管理员后，请删除 SeedAdmin.razor 对应的路由！" -ForegroundColor Red
Write-Host ""
Write-Host "========================================" -ForegroundColor Cyan
