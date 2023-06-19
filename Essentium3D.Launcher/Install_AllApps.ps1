# Set the paths to the three PowerShell scripts
$script1Path = ".\Test_HMI_1\Install_HMI_1.ps1"
$script2Path = ".\API\Install_API.ps1"
$script3Path = ".\Test_HMI_2\Install_HMI_2.ps1"

# Execute the first script
Write-Host "Executing Install HMI 1..."
& $script1Path

# Execute the second script
Write-Host "Executing Install API..."
& $script2Path

# Execute the third script
Write-Host "Executing Install HMI 2..."
& $script3Path

Write-Host "All scripts executed."
