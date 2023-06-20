# Set the paths to the three PowerShell scripts
$folderPath = (Get-Item -Path ".\" -Verbose).FullName

# Execute the first script
Write-Host "Executing Install HMI 1..."

# Set the user environment variable
[Environment]::SetEnvironmentVariable("Essentium3D_HSE240_HMI_1", $folderPath + "\Test_HMI_1\", "User")


# Execute the second script
Write-Host "Executing Install API..."

# Set the user environment variable
[Environment]::SetEnvironmentVariable("Essentium3D_HSE240_API", $folderPath + "\API\", "User")

# Execute the third script
Write-Host "Executing Install HMI 2..."
[Environment]::SetEnvironmentVariable("Essentium3D_HSE240_HMI_2", $folderPath + "\Test_HMI_2\", "User")

Write-Host "All scripts executed."
