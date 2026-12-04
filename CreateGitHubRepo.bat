@echo off
setlocal EnableExtensions EnableDelayedExpansion
cd /d "%~dp0"

cls
echo ================================================
echo       GITHUB REPOSITORY CREATOR
echo ================================================
echo.
echo This script works in the folder where this BAT file is located.
echo It will create a GitHub repository or connect to an existing one,
echo then commit and push the files in this folder.
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git is not installed.
    echo Install Git for Windows: https://git-scm.com/download/win
    pause
    exit /b 1
)

where gh >nul 2>&1
if errorlevel 1 (
    echo ERROR: GitHub CLI is not installed.
    echo Install it with: winget install --id GitHub.cli -e
    echo Then close and reopen this window and run this BAT again.
    pause
    exit /b 1
)

gh auth status >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not signed in. Opening GitHub browser login...
    gh auth login --hostname github.com --git-protocol https --web
    if errorlevel 1 (
        echo ERROR: GitHub login did not complete.
        pause
        exit /b 1
    )
)

set "GH_USER="
set "GH_ID="
for /f "delims=" %%A in ('gh api user --jq .login') do set "GH_USER=%%A"
for /f "delims=" %%A in ('gh api user --jq .id') do set "GH_ID=%%A"
if not defined GH_USER (
    echo ERROR: Could not read the signed-in GitHub username.
    pause
    exit /b 1
)

echo Signed in as: %GH_USER%
echo.
set "REPO_NAME=NOVA-Launcher"
set /p "REPO_NAME=Repository name [NOVA-Launcher]: "
if not defined REPO_NAME set "REPO_NAME=NOVA-Launcher"

set "VISIBILITY_FLAG=--public"
set /p "VISIBILITY=Visibility (public/private) [public]: "
if /I "%VISIBILITY%"=="private" set "VISIBILITY_FLAG=--private"
if /I not "%VISIBILITY%"=="" if /I not "%VISIBILITY%"=="public" if /I not "%VISIBILITY%"=="private" (
    echo Invalid visibility. Use public or private.
    pause
    exit /b 1
)

set "DESCRIPTION=NOVA project repository"
set /p "DESCRIPTION=Repository description [NOVA project repository]: "
if not defined DESCRIPTION set "DESCRIPTION=NOVA project repository"

set "FULL_REPO=%GH_USER%/%REPO_NAME%"
echo.
echo Target: https://github.com/%FULL_REPO%
echo Folder: %CD%
echo.

if not exist ".git" (
    git init -b main
    if errorlevel 1 (
        echo ERROR: Could not initialise Git in this folder.
        pause
        exit /b 1
    )
)

git branch -M main
if errorlevel 1 (
    echo ERROR: Could not set the local branch to main.
    pause
    exit /b 1
)

for /f "delims=" %%A in ('git config user.name') do set "GIT_AUTHOR=%%A"
if not defined GIT_AUTHOR git config user.name "%GH_USER%"
for /f "delims=" %%A in ('git config user.email') do set "GIT_EMAIL=%%A"
if not defined GIT_EMAIL git config user.email "%GH_ID%+%GH_USER%@users.noreply.github.com"

echo Staging files in this folder...
git add -A
if errorlevel 1 (
    echo ERROR: git add failed.
    pause
    exit /b 1
)

echo.
echo Files that will be included in the repository:
git status --short
echo.
echo IMPORTANT: Check the list above. Make sure it does not contain passwords,
echo API tokens, private keys, .env files, or other secrets.
set "CONFIRM_FILES="
set /p "CONFIRM_FILES=Continue and publish these files to GitHub? (Y/N): "
if /I not "%CONFIRM_FILES%"=="Y" (
    echo Cancelled. No files were pushed to GitHub. Staged files remain local.
    pause
    exit /b 0
)

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "Initial project commit"
    if errorlevel 1 (
        echo ERROR: Git commit failed.
        pause
        exit /b 1
    )
) else (
    git rev-parse --verify HEAD >nul 2>&1
    if errorlevel 1 (
        echo ERROR: There are no files to commit. Add project files and try again.
        pause
        exit /b 1
    )
)

gh repo view "%FULL_REPO%" --json name --jq .name >nul 2>&1
if errorlevel 1 (
    echo Creating a new GitHub repository...
    gh repo create "%REPO_NAME%" %VISIBILITY_FLAG% --source=. --remote=origin --push --description "%DESCRIPTION%"
    if errorlevel 1 (
        echo ERROR: GitHub repository creation or first push failed.
        echo Check the GitHub CLI message above. No force-push was attempted.
        pause
        exit /b 1
    )
) else (
    echo Repository already exists. Connecting this folder and pushing to it...
    git remote get-url origin >nul 2>&1
    if errorlevel 1 (
        git remote add origin "https://github.com/%FULL_REPO%.git"
    ) else (
        git remote set-url origin "https://github.com/%FULL_REPO%.git"
    )
    if errorlevel 1 (
        echo ERROR: Could not configure the origin remote.
        pause
        exit /b 1
    )
    git push -u origin main
    if errorlevel 1 (
        echo ERROR: Push failed. The remote may contain unrelated commits.
        echo This script intentionally does not force-push or overwrite remote history.
        pause
        exit /b 1
    )
)

echo.
echo ================================================
echo SUCCESS! Repository is ready:
echo https://github.com/%FULL_REPO%
echo ================================================
echo.
echo Send this repository URL in ChatGPT. If the repository is public,
echo or the connected GitHub account has access, the assistant can inspect it.
echo.
pause
exit /b 0
