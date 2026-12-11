document.addEventListener("DOMContentLoaded", function () {
    const selectTipo = document.getElementById("TipoUsuario");
    const blocoConvidado = document.getElementById("campos-ouvinte");
    const blocoAdministrador = document.getElementById("campos-administrador");
    const boxBanner = document.getElementById("box-banner");
    const boxFoto = document.getElementById("box-foto");

    function alternarCampos() {
        if (!selectTipo) return;

        if (selectTipo.value === "Administrador") {
            blocoConvidado.style.display = "none";
            blocoAdministrador.style.display = "flex";
            boxBanner.style.display = "block";
            boxFoto.classList.remove("sem-banner");
        } else {
            blocoConvidado.style.display = "flex";
            blocoAdministrador.style.display = "none";
            boxBanner.style.display = "none";
            boxFoto.classList.add("sem-banner");
        }
    }

    alternarCampos();
    selectTipo.addEventListener("change", alternarCampos);
});

console.log("teste2")