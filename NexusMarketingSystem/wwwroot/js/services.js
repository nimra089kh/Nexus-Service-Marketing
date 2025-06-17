console.log("services.js loaded");

// Work at Nexus Modal
const workModal = document.getElementById('workAtNexusModal');
if (workModal) {
    workModal.addEventListener('shown.bs.modal', function () {
        const loginTab = new bootstrap.Tab(document.getElementById('work-login-tab'));
        loginTab.show();
    });
}

// Auth Modal
const authModal = document.getElementById('authModal');
if (authModal) {
    authModal.addEventListener('shown.bs.modal', function () {
        const loginTab = new bootstrap.Tab(document.getElementById('auth-login-tab'));
        loginTab.show();
    });
}


// coverage area
document.addEventListener("DOMContentLoaded", function () {
    const searchInput = document.getElementById("areaSearch");
    const cards = document.querySelectorAll(".service-area-card");
    const resultDiv = document.getElementById("searchResult");

    searchInput.addEventListener("input", function () {
        const searchValue = this.value.trim().toLowerCase();
        let matchCount = 0;

        cards.forEach(card => {
            const city = card.getAttribute("data-city");
            const matches = city.includes(searchValue);
            card.style.display = matches ? "block" : "none";
            if (matches) matchCount++;
        });

        
        resultDiv.classList.remove("text-success", "text-danger");

        if (searchValue.length === 0) {
            resultDiv.textContent = "";
        } else if (matchCount === 0) {
            resultDiv.textContent = "No matching areas found.";
            resultDiv.classList.add("text-danger");
        } else {
            resultDiv.textContent = `${matchCount} area(s) found.`;
            resultDiv.classList.add("text-success");
        }
    });
});



//network map
document.addEventListener("DOMContentLoaded", function () {
    var map = L.map('map').setView([30.3753, 69.3451], 5.5);

    L.tileLayer('https://{s}.basemaps.cartocdn.com/light_all/{z}/{x}/{y}{r}.png', {
        attribution: '&copy; OpenStreetMap contributors & CartoDB',
        subdomains: 'abcd',
        maxZoom: 19
    }).addTo(map);

    const serviceIcons = {
        "Internet": '<i class="fas fa-wifi me-3"></i>',
        "Installation": '<i class="fas fa-tools me-3"></i>',
        "Business Support": '<i class="fas fa-headset me-3"></i>',
        "Landline": '<i class="fas fa-phone me-3"></i>',
        "Broadband": '<i class="fas fa-network-wired me-3"></i>'
    };

    fetch("/Services/GetServiceAreas")
        .then(response => response.json())
        .then(data => {
            data.forEach(area => {
                const servicesHtml = area.services.map(service => {
                    const icon = serviceIcons[service] || '<i class="fas fa-cog me-3"></i>';
                    return `<div class="service-item">${icon} ${service}</div>`;
                }).join("");

                const popupContent = `
                        <div>
                             <strong class="city">${area.city}</strong>
                            
                            ${servicesHtml}
                        </div>
                    `;

                const marker = L.circleMarker([area.lat, area.lng], {
                    radius: 10,
                    fillColor: '#FF7043',
                    color: '#FF7043',
                    weight: 1,
                    opacity: 1,
                    fillOpacity: 0.8
                }).addTo(map);

                // Bind popup but only show/hide on hover
                marker.bindPopup(popupContent, {
                    autoClose: false,
                    closeOnClick: false,
                    closeButton: false
                });

                marker.on('mouseover', function () {
                    this.openPopup();
                });

                marker.on('mouseout', function () {
                    this.closePopup();
                });
            });
        })
        .catch(error => {
            console.error("Error loading map data:", error);
        });
});
    


    






//horizontal tab

    document.addEventListener("DOMContentLoaded", function () {
        const links = document.querySelectorAll('.services-scroll a');
        links.forEach(link => {
        link.addEventListener('click', function () {
            links.forEach(l => l.classList.remove('active'));
            this.classList.add('active');
        });
        });
    });
 function updateScrollButtons() {
    const scrollContainer = document.getElementById('servicesScroll');
    const leftBtn = document.querySelector('.scroll-btn.left');
    const rightBtn = document.querySelector('.scroll-btn.right');

    leftBtn.disabled = scrollContainer.scrollLeft <= 0;
    rightBtn.disabled = scrollContainer.scrollLeft + scrollContainer.offsetWidth >= scrollContainer.scrollWidth;
}

function scrollTabsLeft() {
    const scrollContainer = document.getElementById('servicesScroll');
    scrollContainer.scrollBy({ left: -200, behavior: 'smooth' });
    setTimeout(updateScrollButtons, 300); 
}
function scrollTabsRight() {
    const scrollContainer = document.getElementById('servicesScroll');
    scrollContainer.scrollBy({ left: 200, behavior: 'smooth' });
    setTimeout(updateScrollButtons, 300);
}

document.addEventListener("DOMContentLoaded", function () {
    updateScrollButtons();

 
    document.getElementById('servicesScroll').addEventListener('scroll', updateScrollButtons);
});

    document.addEventListener("DOMContentLoaded", function () {
        const links = document.querySelectorAll('.services-scroll a');
        links.forEach(link => {
        link.addEventListener('click', function () {
            links.forEach(l => l.classList.remove('active'));
            this.classList.add('active');
        });
        });
    });



document.addEventListener('DOMContentLoaded', function () { window.setTimeout(document.querySelector('svg').classList.add('animated'), 1000); })

