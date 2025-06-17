document.addEventListener("DOMContentLoaded", function () {
    // Admin Dashboard
    const adminsidebar = document.getElementById('adminsidebar');
    const admintoggleBtn = document.getElementById('admintoggleSidebarBtn');
    const adminmainContent = document.querySelector('.adminmain-content');
  
    if (adminsidebar && admintoggleBtn) {
      admintoggleBtn.addEventListener('click', () => {
        const isOpen = adminsidebar.style.left === '0px';
        adminsidebar.style.left = isOpen ? '-200px' : '0px';
        adminmainContent.style.marginLeft = isOpen ? '0' : '200px';
      });
  

      const userGrowthChart = document.getElementById('userGrowthChart');
      const revenueChart = document.getElementById('revenueChart');
  
      if (userGrowthChart && revenueChart) {
        new Chart(userGrowthChart, {
          type: 'line',
          data: {
            labels: ['Jan', 'Feb', 'Mar', 'Apr'],
            datasets: [{
              label: 'New Users',
              data: [100, 150, 120, 200],
              borderColor: '#0d6efd',
              tension: 0.4
            }]
          }
        });
  
        new Chart(revenueChart, {
          type: 'bar',
          data: {
            labels: ['Jan', 'Feb', 'Mar', 'Apr'],
            datasets: [{
              label: 'Revenue (PKR)',
              data: [50000, 60000, 55000, 70000],
              backgroundColor: '#28a745',
            }]
          }
        });
      }
    }
  
    // Employee Dashboard
    const employeesidebar = document.getElementById('employeesidebar');
    const employeetoggleBtn = document.getElementById('employeetoggleSidebarBtn');
    const employeemainContent = document.querySelector('.employeemain-content');
  
    if (employeesidebar && employeetoggleBtn) {
      employeetoggleBtn.addEventListener('click', () => {
        const isOpen = employeesidebar.style.left === '0px';
        employeesidebar.style.left = isOpen ? '-200px' : '0px';
        employeemainContent.style.marginLeft = isOpen ? '0' : '200px';
      });
  
      const taskChart = document.getElementById('taskChart');
      const performanceChart = document.getElementById('performanceChart');
  
      if (taskChart && performanceChart) {
        new Chart(taskChart, {
          type: 'doughnut',
          data: {
            labels: ['Completed', 'Pending'],
            datasets: [{
              data: [18, 7],
              backgroundColor: ['#28a745', '#dc3545']
            }]
          }
        });
  
        new Chart(performanceChart, {
          type: 'line',
          data: {
            labels: ['Jan', 'Feb', 'Mar', 'Apr'],
            datasets: [{
              label: 'Tasks Completed',
              data: [12, 15, 17, 18],
              borderColor: '#0d6efd',
              tension: 0.3
            }]
          }
        });
      }
    }
  
    // Customer Dashboard Functions
    window.logout = function () {
      alert("You have been logged out.");
    };
  
    window.editProfile = function () {
      alert("Edit profile functionality is not implemented yet.");
    };
  });

  