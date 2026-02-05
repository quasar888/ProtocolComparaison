# Create in: C:\Users\Cle\source\repos\ProtocolComparaison\ProtocolCompareApp\PushToGitHub.ps1

$ErrorActionPreference = "Stop"

$githubUsername = "quasar888"
$githubPassword = "Blazor18)"
$repoName = "ProtocolComparaison"
$projectDir = "."

Write-Host "GitHub Push Setup for ProtocolComparaison"
Write-Host "=========================================="
Write-Host ""

if (-not (Test-Path ".git")) {
    Write-Host "Initializing Git repository..."
    git init
} else {
    Write-Host "Git repository already initialized"
}

Write-Host ""
Write-Host "Configuring Git user..."
git config user.name $githubUsername
git config user.email "quasar888@github.com"

Write-Host ""
Write-Host "Creating .gitignore file..."
@"
bin/
obj/
.vs/
*.user
*.suo
*.cache
packages/
"@ | Out-File -FilePath ".gitignore" -Encoding UTF8

Write-Host ""
Write-Host "Creating README.md..."
@"
# Protocol Comparison Application

A C# .NET console application comparing telecommunication protocols.

## Protocols Covered
- RPC (Remote Procedure Call)
- Message Queue (RabbitMQ)
- REST API
- WebSocket
- gRPC
- SignalR

## How to Run
1. dotnet restore
2. dotnet build
3. dotnet run

## Features
- Interactive protocol comparison
- Practical implementation examples
- Performance characteristics
- Use case recommendations
"@ | Out-File -FilePath "README.md" -Encoding UTF8

Write-Host ""
Write-Host "Adding files to Git..."
git add .

Write-Host ""
Write-Host "Committing changes..."
git commit -m "Initial commit: Protocol Comparison Application"

Write-Host ""
Write-Host "Setting up GitHub remote..."
$remoteUrl = "https://github.com/$githubUsername/$repoName.git"
git remote add origin $remoteUrl 2>$null
git remote set-url origin $remoteUrl

Write-Host ""
Write-Host "Configuring Git credentials..."
$credentialHelper = "store"
git config --global credential.helper $credentialHelper

$credentialFile = "$env:USERPROFILE\.git-credentials"
$credentialContent = "https://$githubUsername`:$githubPassword@github.com"
$credentialContent | Out-File -FilePath $credentialFile -Encoding ASCII

Write-Host ""
Write-Host "Pushing to GitHub repository..."
Write-Host "Repository: $remoteUrl"
Write-Host ""

git push -u origin main

if ($LASTEXITCODE -eq 0) {
    Write-Host ""
    Write-Host "SUCCESS: Project pushed to GitHub!"
    Write-Host "Repository URL: https://github.com/$githubUsername/$repoName"
} else {
    Write-Host ""
    Write-Host "ERROR: Push failed. Checking for alternative branch..."
    
    git push -u origin master 2>$null
    
    if ($LASTEXITCODE -eq 0) {
        Write-Host ""
        Write-Host "SUCCESS: Project pushed to GitHub (master branch)!"
        Write-Host "Repository URL: https://github.com/$githubUsername/$repoName"
    } else {
        Write-Host ""
        Write-Host "ERROR: Could not push to GitHub."
        Write-Host "Please check:"
        Write-Host "1. Repository exists: https://github.com/$githubUsername/$repoName"
        Write-Host "2. Credentials are correct"
        Write-Host "3. Network connectivity"
    }
}

Write-Host ""
Write-Host "Git status:"
git status

Write-Host ""
Write-Host "Remote configuration:"
git remote -v