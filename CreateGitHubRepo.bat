@echo off
setlocal EnableExtensions
cd /d "%~dp0"

cls
echo ================================================
echo       GITHUB REPOSITORY CREATOR
echo ================================================
echo.
echo Folder: %CD%
echo This script creates a GitHub repository or pushes this folder
echo to an existing repository, after showing you the files first.
echo.

where git >nul 2>&1
if errorlevel 1 (
    echo ERROR: Git for Windows is not installed.
    echo Install it from: https://git-scm.com/download/win
    echo Then reopen this window and run this BAT again.
    pause
    exit /b 1
)

where gh >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not installed. Trying to install it automatically...
    echo.
    where winget >nul 2>&1
    if errorlevel 1 (
        echo ERROR: Windows Package Manager ^(winget^) is not available.
        echo Install GitHub CLI manually from:
        echo https://cli.github.com/
        echo Then reopen this window and run this BAT again.
        pause
        exit /b 1
    )

    winget install --id GitHub.cli --exact --source winget --accept-package-agreements --accept-source-agreements
    if errorlevel 1 (
        echo.
        echo WARNING: Automatic installation did not complete successfully.
        echo You can install GitHub CLI manually from:
        echo https://cli.github.com/
        pause
        exit /b 1
    )

    rem Refresh PATH for this BAT process; winget usually updates only new terminals.
    if exist "%ProgramFiles%\GitHub CLI\gh.exe" set "PATH=%ProgramFiles%\GitHub CLI;%PATH%"
    if exist "%LOCALAPPDATA%\Programs\GitHub CLI\gh.exe" set "PATH=%LOCALAPPDATA%\Programs\GitHub CLI;%PATH%"
)

where gh >nul 2>&1
if errorlevel 1 (
    echo.
    echo GitHub CLI was installed, but this window cannot find gh.exe yet.
    echo Close this window, open a new one, and run this BAT again.
    echo If it still fails, install manually from https://cli.github.com/
    pause
    exit /b 1
)

gh auth status >nul 2>&1
if errorlevel 1 (
    echo GitHub CLI is not signed in. Starting secure browser login...
    gh auth login --hostname github.com --git-protocol https --web
    if errorlevel 1 (
        echo ERROR: GitHub browser login did not complete.
        pause
        exit /b 1
    )
)

gh auth setup-git >nul 2>&1
if errorlevel 1 (
    echo WARNING: Could not configure Git credential helper automatically.
    echo Git push may ask you to authenticate.
)

set "GH_USER="
set "GH_ID="
for /f "delims=" %%A in ('gh api user --jq .login 2^>nul') do set "GH_USER=%%A"
for /f "delims=" %%A in ('gh api user --jq .id 2^>nul') do set "GH_ID=%%A"
if not defined GH_USER (
    echo ERROR: Could not read the signed-in GitHub username.
    pause
    exit /b 1
)

echo.
echo Signed in to GitHub as: %GH_USER%
echo.
set "REPO_NAME=NOVA-Launcher"
set /p "REPO_NAME=Repository name [NOVA-Launcher]: "
if not defined REPO_NAME set "REPO_NAME=NOVA-Launcher"
if not "%REPO_NAME:\=%"=="%REPO_NAME%" goto InvalidRepoName
if not "%REPO_NAME:/=%"=="%REPO_NAME%" goto InvalidRepoName

set "VISIBILITY_FLAG=--public"
set /p "VISIBILITY=Visibility (public/private) [public]: "
if /I "%VISIBILITY%"=="private" set "VISIBILITY_FLAG=--private"
if /I not "%VISIBILITY%"=="" if /I not "%VISIBILITY%"=="public" if /I not "%VISIBILITY%"=="private" goto InvalidVisibility

set "DESCRIPTION=NOVA project repository"
set /p "DESCRIPTION=Repository description [NOVA project repository]: "
if not defined DESCRIPTION set "DESCRIPTION=NOVA project repository"

set "FULL_REPO=%GH_USER%/%REPO_NAME%"
set "TARGET_URL=https://github.com/%FULL_REPO%.git"
echo.
echo Target repository: https://github.com/%FULL_REPO%
echo Local folder:      %CD%
echo.

if not exist ".git" (
    git init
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

for /f "delims=" %%A in ('git config user.name 2^>nul') do set "GIT_AUTHOR=%%A"
if not defined GIT_AUTHOR git config user.name "%GH_USER%"
for /f "delims=" %%A in ('git config user.email 2^>nul') do set "GIT_EMAIL=%%A"
if not defined GIT_EMAIL git config user.email "%GH_ID%+%GH_USER%@users.noreply.github.com"

echo Staging files in this folder...
git add -A
if errorlevel 1 (
    echo ERROR: git add failed.
    pause
    exit /b 1
)

echo.
echo Files staged for upload:
git status --short
echo.
echo IMPORTANT: Make sure the list does not contain passwords, API tokens,
echo private keys, .env files, or other confidential information.
set "CONFIRM_FILES="
set /p "CONFIRM_FILES=Publish these files to GitHub? Type Y to continue: "
if /I not "%CONFIRM_FILES%"=="Y" (
    echo Cancelled. Nothing was pushed to GitHub. Staged files remain local.
    pause
    exit /b 0
)

git diff --cached --quiet
if errorlevel 1 (
    git commit -m "Publish project files"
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
    echo Creating GitHub repository...
    git remote get-url origin >nul 2>&1
    if not errorlevel 1 (
        echo An origin remote is already configured:
        git remote get-url origin
        echo The existing origin will be replaced with %TARGET_URL% only after confirmation.
        set "CONFIRM_REMOTE="
        set /p "CONFIRM_REMOTE=Replace origin and use the new GitHub repository? (Y/N): "
        if /I not "%CONFIRM_REMOTE%"=="Y" (
            echo Cancelled before repository creation/push.
            pause
            exit /b 0
        )
        git remote set-url origin "%TARGET_URL%"
    ) else (
        git remote add origin "%TARGET_URL%"
    )
    if errorlevel 1 (
        echo ERROR: Could not configure the origin remote.
        pause
        exit /b 1
    )
    gh repo create "%REPO_NAME%" %VISIBILITY_FLAG% --source=. --remote=origin --push --description "%DESCRIPTION%"
    if errorlevel 1 (
        echo ERROR: Repository creation or first push failed.
        echo Check the GitHub CLI message above. No force-push was attempted.
        pause
        exit /b 1
    )
) else (
    echo Repository already exists. Checking origin remote...
    git remote get-url origin >nul 2>&1
    if errorlevel 1 (
        git remote add origin "%TARGET_URL%"
    ) else (
        git remote get-url origin | findstr /I /X /C:"%TARGET_URL%" >nul
        if errorlevel 1 (
            echo Current origin:
            git remote get-url origin
            echo Target origin:  %TARGET_URL%
            set "CONFIRM_REMOTE="
            set /p "CONFIRM_REMOTE=Change origin to the target repository? (Y/N): "
            if /I not "%CONFIRM_REMOTE%"=="Y" (
                echo Cancelled. The current origin was not changed.
                pause
                exit /b 0
            )
            git remote set-url origin "%TARGET_URL%"
        )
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
echo Send this repository URL in ChatGPT. The assistant can inspect it if it is
echo public or the connected GitHub account has permission to access it.
echo.
pause
exit /b 0

:InvalidRepoName
echo ERROR: Use only a repository name, without slashes or folder paths.
pause
exit /b 1

:InvalidVisibility
echo ERROR: Visibility must be public or private.
pause
exit /b 1
