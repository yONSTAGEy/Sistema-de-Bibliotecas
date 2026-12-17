const menuToggle = document.getElementById("menuToggle");
const menuClose = document.getElementById("menuClose");
const sidebar = document.querySelector(".sidebar");

function alternarMenu(){
    if(!sidebar) return;

    sidebar.classList.toggle("open");

    const aberto = sidebar.classList.contains("open");

    menuToggle?.setAttribute("aria-expanded", aberto);
}

menuToggle?.addEventListener("click", alternarMenu)
menuClose?.addEventListener("click", alternarMenu)
