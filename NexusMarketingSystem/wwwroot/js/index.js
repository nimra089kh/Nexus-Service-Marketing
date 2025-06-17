document.addEventListener("DOMContentLoaded", function () {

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

    // Back-to-top Button
    const btn = document.querySelector('.button');
    if (btn) {
        window.addEventListener('scroll', () => {
            if (window.scrollY > 300) {
                btn.style.display = 'flex';
            } else {
                btn.style.display = 'none';
            }
        });

        btn.addEventListener('click', () => {
            window.scrollTo({ top: 0, behavior: 'smooth' });
        });
    }

});


window.addEventListener("load", function () {
    setTimeout(() => {
        document.getElementById("loader").style.display = "none"; 
        document.body.classList.remove("loading"); 
    }, 2000); 
});

const nav = document.querySelectorAll(".nav-link ");

nav.forEach(item => {
  item.addEventListener("click", function () {
    nav.forEach(i => i.classList.remove("active")); 
    this.classList.add("active"); 
  });
});


window.addEventListener("load", function () {
    const loader = document.getElementById("loader");
    const mediaElements = document.querySelectorAll("img, video");
    
    if (mediaElements.length === 0) {
        loader.style.display = "none";
        document.body.classList.remove("loading");
        return;
    }

    let loadedMedia = 0;

    function checkAllLoaded() {
        loadedMedia++;
        console.log(`Loaded: ${loadedMedia} / ${mediaElements.length}`); 

        if (loadedMedia === mediaElements.length) {
            setTimeout(() => {
                loader.style.display = "none";
                document.body.classList.remove("loading"); 
            }, 500); 
        }
    }

    mediaElements.forEach((element) => {
        if (element.complete || element.readyState >= 3) {
            checkAllLoaded(); 
        } else {
            element.addEventListener("load", checkAllLoaded);
            element.addEventListener("error", checkAllLoaded); 
        }
    });
});



// testimonials
//$(document).ready(function(){
//    $("#custom_slider").carousel({
//        interval: 2000, 
//        pause: "hover" 
//    });
//});


// contact and support section
function openChat(event) {

        if (event) event.preventDefault(); 
    
    document.getElementById("chat-box").style.display = "block";
}
function closeChat() {
    document.getElementById("chat-box").style.display = "none";
}
function sendMessage() {
    var input = document.getElementById("chat-input");
    var message = input.value;
    if (message.trim() !== "") {
        var chatContent = document.getElementById("chat-content");
        var newMessage = document.createElement("p");
        newMessage.textContent = "You: " + message;
        chatContent.appendChild(newMessage);
        input.value = "";
        chatContent.scrollTop = chatContent.scrollHeight;
    }
}
    document.addEventListener("DOMContentLoaded", function () {
    const btn = document.querySelector('.button');

    window.addEventListener('scroll', () => {
      if (window.scrollY > 300) {
        btn.style.display = 'flex';
      } else {
        btn.style.display = 'none';
      }
    });

    btn.addEventListener('click', () => {
        window.scrollTo({
            top: 0,
            behavior: 'smooth'
        });
    });
  });


