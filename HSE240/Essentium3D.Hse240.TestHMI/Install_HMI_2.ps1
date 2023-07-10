# Get the current folder path
$folderPath = (Get-Item -Path ".\" -Verbose).FullName

# Set the user environment variable
[Environment]::SetEnvironmentVariable("Essentium3D_HSE240_HMI_2", $folderPath, "User")

# Display the updated environment variable value
Write-Host "The folder path '$folderPath' has been saved as 'Essentium3D_HSE240_HMI_2' environment variable for the current user."
