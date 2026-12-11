
document.addEventListener("DOMContentLoaded", function () {

    // BOTÃO VOLTAR
    const botaoVoltar = document.querySelector(".voltar button");

    if (botaoVoltar) {
        botaoVoltar.addEventListener("click", function () {
            window.history.back();
        });
    }

    // FAVORITAR MÚSICAS
    const botoesFavorito = document.querySelectorAll(".favorito");

    botoesFavorito.forEach(function (botao) {
        botao.addEventListener("click", function () {

            const icone = botao.querySelector("i");

            if (icone.classList.contains("fa-regular")) {
                icone.classList.remove("fa-regular");
                icone.classList.add("fa-solid");
                botao.classList.add("favoritado");
            } else {
                icone.classList.remove("fa-solid");
                icone.classList.add("fa-regular");
                botao.classList.remove("favoritado");
            }

        });
    });

    // MOSTRAR E OCULTAR LETRA
const botaoLetra = document.querySelector(".letra");
const letraMusica = document.querySelector("#letra-musica");

if (botaoLetra && letraMusica) {
    botaoLetra.addEventListener("click", function () {

        const estaOculta = letraMusica.hidden;

        letraMusica.hidden = !estaOculta;

        botaoLetra.textContent = estaOculta
            ? "Ocultar letra"
            : "Mostrar letra";

    });
}

    // VER DISCOGRAFIA
    const botaoDiscografia = document.querySelector(".titulo-populares button");
    const albuns = document.querySelector(".capas");

    if (botaoDiscografia && albuns) {
        botaoDiscografia.addEventListener("click", function () {

            const expandido = albuns.classList.toggle("discografia-expandida");

            botaoDiscografia.textContent = expandido
                ? "Mostrar menos"
                : "Ver discografia";

        });
    }

});
