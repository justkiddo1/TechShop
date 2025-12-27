function loadUserRole(userId, username, roleId) {
    console.log("roleId:", roleId);
    document.getElementById("Username").value = username;
    document.getElementById("UserId").value = userId;

     // Reset radio buttons
    document.getElementById("AdminRole").checked = false;
    document.getElementById("EmployeeRole").checked = false;
    document.getElementById("UserRole").checked = false;

    // Set radio based on roleId
    if (roleId == 1) {
        document.getElementById("AdminRole").checked = true;
    } else if (roleId == 2) {
        document.getElementById("UserRole").checked = true;
    } else if (roleId == 3) {
        document.getElementById("EmployeeRole").checked = true;
    }
}