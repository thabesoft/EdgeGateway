<#
.SYNOPSIS
    dev 构建通过后，squash 合并到 master 并推送。
.EXAMPLE
    ./publish.ps1 "重构: 配置映射"
    ./publish.ps1 "修复: 生命周期" -SkipBuild
#>
param(
    [Parameter(Mandatory = $true, Position = 0)]
    [string]$Message,
    [switch]$SkipBuild
)

$ErrorActionPreference = 'Stop'
Set-Location $PSScriptRoot

if ((git rev-parse --abbrev-ref HEAD) -ne 'dev') { throw "不在 dev 分支" }
if (git status --porcelain) { throw "工作区有未提交改动" }

if (-not $SkipBuild) {
    dotnet build ThabeSoft.EdgeGateway.slnx
    if ($LASTEXITCODE -ne 0) { throw "构建失败，中止" }
}

git checkout master
git merge --squash dev
git commit -m $Message
git push origin master
git checkout dev
Write-Host "✓ 已发布" -ForegroundColor Green