document.addEventListener("DOMContentLoaded", () => {
    const containerLista = document.querySelector(".lista-musicas");
    const favoritosSalvos = JSON.parse(localStorage.getItem("musichub_favoritos")) || [];
    const removidasFixas = JSON.parse(localStorage.getItem("musichub_removidas_fixas")) || [];


    document.querySelectorAll(".lista-musicas .musica").forEach((card) => {
        const titulo = card.querySelector(".musica-dados h3").textContent.trim();
        if (removidasFixas.includes(titulo)) {
            card.remove();
        }
    });


    favoritosSalvos.forEach((musica) => {

        const jaExisteNaTela = Array.from(document.querySelectorAll(".musica-dados h3"))
            .some((h3) => h3.textContent.trim() === musica.titulo);

        if (!jaExisteNaTela) {
            const divMusica = document.createElement("div");
            divMusica.classList.add("musica");
            divMusica.innerHTML = `
                <button class="botao-musica" type="button">
                    <i class="fa-solid fa-wave-square"></i>
                </button>
                <img class="capa-musica" src="${musica.capa}" alt="">
                <div class="musica-dados">
                    <h3>${musica.titulo}</h3>
                    <p>${musica.artista}</p>
                </div>
                <span class="duracao">${musica.duracao}</span>
                <button class="favorito favoritado" type="button" aria-label="Desfavoritar">
                    <i class="fa-solid fa-heart"></i>
                </button>
                <button class="opcoes-musica" type="button" aria-label="Opções">
                    <i class="fa-solid fa-ellipsis-vertical"></i>
                </button>
            `;
            containerLista.appendChild(divMusica);
        }
    });


    const todosBotoesFavorito = document.querySelectorAll(".favorito");

    todosBotoesFavorito.forEach((botao) => {
        const icone = botao.querySelector("i");
        botao.classList.add("favoritado");
        icone.classList.remove("fa-regular");
        icone.classList.add("fa-solid");

        botao.addEventListener("click", () => {
            const cardMusica = botao.closest(".musica");
            const titulo = cardMusica.querySelector(".musica-dados h3").textContent.trim();


            let atuais = JSON.parse(localStorage.getItem("musichub_favoritos")) || [];
            atuais = atuais.filter((m) => m.titulo !== titulo);
            localStorage.setItem("musichub_favoritos", JSON.stringify(atuais));

            const fixas = JSON.parse(localStorage.getItem("musichub_removidas_fixas")) || [];
            if (!fixas.includes(titulo)) {
                fixas.push(titulo);
                localStorage.setItem("musichub_removidas_fixas", JSON.stringify(fixas));
            }

            botao.classList.remove("favoritado");
            icone.classList.replace("fa-solid", "fa-regular");
            cardMusica.classList.add("removendo");

            setTimeout(() => {
                cardMusica.remove();
            }, 300);
        });
    });
});