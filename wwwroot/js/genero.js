const favoritos = document.querySelectorAll(".favorito");


favoritos.forEach((botao) => {


    botao.addEventListener("click", () => {

        botao.classList.toggle("favoritado");

        const icone = botao.querySelector("i");

        if (botao.classList.contains("favoritado")) {


            icone.classList.remove("fa-regular");
            icone.classList.add("fa-solid");

        } 
        else {

            icone.classList.remove("fa-solid");
            icone.classList.add("fa-regular");

        }

    });
});


// ======= CARROSSEL


const carrosselGeneros = document.querySelector(".card-fundo");
const setaAnterior = document.querySelector(".seta-genero.anterior");
const setaProxima = document.querySelector(".seta-genero.proxima");
const indicadoresContainer = document.querySelector(".indicadores-generos");

let paginaAtual = 0;
let totalPaginas = 0;


// CALCULAR QUANTIDADE DE PÁGINAS

function calcularPaginas() {   
    const larguraVisivel = carrosselGeneros.clientWidth;

    const limite = carrosselGeneros.scrollWidth - larguraVisivel;

    totalPaginas = Math.ceil(limite / larguraVisivel) + 1;
    criarIndicadores();    atualizarCarrossel();
}


// CRIAR INDICADORES
function criarIndicadores() {   
    indicadoresContainer.innerHTML = "";

    for (let i = 0; i < totalPaginas; i++) {   
          const indicador = document.createElement("button");

        indicador.classList.add("indicador-genero");

        indicador.addEventListener("click", () => {           
            paginaAtual = i;

            carrosselGeneros.scrollTo({                
                left: Math.min(                   
                     i * carrosselGeneros.clientWidth, carrosselGeneros.scrollWidth - carrosselGeneros.clientWidth                
                    ),                
                    behavior: "smooth"            
                });

            atualizarCarrossel();        
        });


        indicadoresContainer.appendChild(indicador);    
    }}


// ATUALIZAR CARROSSEL
function atualizarCarrossel() {    
    const limite =
            carrosselGeneros.scrollWidth - carrosselGeneros.clientWidth;

    const posicao = carrosselGeneros.scrollLeft;

    paginaAtual = Math.round(posicao / carrosselGeneros.clientWidth);

    paginaAtual = Math.min(paginaAtual, totalPaginas - 1);


    // Atualizar indicadores
    const indicadores = document.querySelectorAll(".indicador-genero");

    indicadores.forEach((indicador, index) => {
                indicador.classList.toggle("ativo", index === paginaAtual);
            });


    // Atualizar setas
    setaAnterior.disabled = posicao <= 1;
    setaProxima.disabled = posicao >= limite - 1;
}


// AVANÇAR
setaProxima.addEventListener("click", () => {
        const largura = carrosselGeneros.clientWidth;

    carrosselGeneros.scrollBy({
                left: largura,
                behavior: "smooth"
            });
        });


// VOLTAR
setaAnterior.addEventListener("click", () => {
        const largura = carrosselGeneros.clientWidth;

    carrosselGeneros.scrollBy({
                left: -largura,
                behavior: "smooth"
            });
        });


// ATUALIZAR AO ROLAR
carrosselGeneros.addEventListener("scroll", atualizarCarrossel);


// ATUALIZAR AO REDIMENSIONAR A TELA
window.addEventListener("resize", calcularPaginas);


// INICIAR
calcularPaginas();