// ======= FAVORITAR BANNER =======
const favoritos = document.querySelectorAll(".favorito");

favoritos.forEach((botao) => {
    botao.addEventListener("click", () => {
        botao.classList.toggle("favoritado");
        const icone = botao.querySelector("i");

        if (botao.classList.contains("favoritado")) {
            icone.classList.remove("fa-regular");
            icone.classList.add("fa-solid");
        } else {
            icone.classList.remove("fa-solid");
            icone.classList.add("fa-regular");
        }
    });
});

// ======= CARROSSEL DE GÊNEROS =======
const carrosselGeneros = document.querySelector(".carrossel-generos");
const setaAnterior = document.querySelector(".seta-genero.anterior");
const setaProxima = document.querySelector(".seta-genero.proxima");
const indicadoresContainer = document.querySelector(".indicadores-generos");

let paginaAtual = 0;
let totalPaginas = 0;

if (carrosselGeneros && indicadoresContainer) {
    function calcularPaginas() {
        const larguraVisivel = carrosselGeneros.clientWidth;
        if (larguraVisivel === 0) return;

        const limite = carrosselGeneros.scrollWidth - larguraVisivel;
        totalPaginas = Math.max(1, Math.ceil(limite / larguraVisivel) + 1);
        criarIndicadores();
        atualizarCarrossel();
    }

    function criarIndicadores() {
        indicadoresContainer.innerHTML = "";

        for (let i = 0; i < totalPaginas; i++) {
            const indicador = document.createElement("button");
            indicador.type = "button";
            indicador.classList.add("indicador-genero");

            indicador.addEventListener("click", () => {
                paginaAtual = i;
                carrosselGeneros.scrollTo({
                    left: Math.min(
                        i * carrosselGeneros.clientWidth,
                        carrosselGeneros.scrollWidth - carrosselGeneros.clientWidth
                    ),
                    behavior: "smooth"
                });
                atualizarCarrossel();
            });

            indicadoresContainer.appendChild(indicador);
        }
    }

    function atualizarCarrossel() {
        const limite = carrosselGeneros.scrollWidth - carrosselGeneros.clientWidth;
        const posicao = carrosselGeneros.scrollLeft;

        paginaAtual = Math.round(posicao / carrosselGeneros.clientWidth);
        paginaAtual = Math.min(paginaAtual, totalPaginas - 1);

        const indicadores = document.querySelectorAll(".indicador-genero");
        indicadores.forEach((indicador, index) => {
            indicador.classList.toggle("ativo", index === paginaAtual);
        });

        if (setaAnterior) setaAnterior.disabled = posicao <= 1;
        if (setaProxima) setaProxima.disabled = posicao >= limite - 1;
    }

    if (setaProxima) {
        setaProxima.addEventListener("click", () => {
            carrosselGeneros.scrollBy({
                left: carrosselGeneros.clientWidth,
                behavior: "smooth"
            });
        });
    }

    if (setaAnterior) {
        setaAnterior.addEventListener("click", () => {
            carrosselGeneros.scrollBy({
                left: -carrosselGeneros.clientWidth,
                behavior: "smooth"
            });
        });
    }

    carrosselGeneros.addEventListener("scroll", atualizarCarrossel);
    window.addEventListener("resize", calcularPaginas);
    calcularPaginas();
}

