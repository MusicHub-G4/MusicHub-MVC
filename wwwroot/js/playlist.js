const filtros = document.querySelectorAll(".filtro");
const grade = document.querySelector("#gradePlaylists");
const ordenar = document.querySelector("#ordenarPlaylist");


const botaoCriar = document.querySelector("#criarPlaylist");


let filtroAtual = "todas";


// FILTRAR PLAYLISTS


filtros.forEach(filtro => {


    filtro.addEventListener("click", () => {


        filtros.forEach(item => item.classList.remove("ativo"));


        filtro.classList.add("ativo");


        filtroAtual = filtro.dataset.filtro;


        aplicarFiltros();


    });


});


// APLICAR FILTROS


function aplicarFiltros() {


    const cards = Array.from(grade.children);


    cards.forEach(card => {


        const tipo = card.dataset.tipo;


        if (filtroAtual === "todas" || tipo === filtroAtual) {
            card.style.display = "";
        } else {
            card.style.display = "none";
        }


    });


}


// ORDENAR PLAYLISTS


ordenar.addEventListener("change", () => {


    const cards = Array.from(grade.children);


    if (ordenar.value === "nome") {


        cards.sort((a, b) => {
            return a.dataset.nome.localeCompare(b.dataset.nome);
        });


    } else {


        cards.sort((a, b) => {
            return Array.from(grade.children).indexOf(a) -
                   Array.from(grade.children).indexOf(b);
        });

    }

    cards.forEach(card => grade.appendChild(card));


    aplicarFiltros();


});

// BOTÃO CRIAR PLAYLIST
botaoCriar.addEventListener("click", () => {


    const nome = prompt("Qual será o nome da sua playlist?");


    if (nome && nome.trim() !== "") {

        const novaPlaylist = document.createElement("article");

        novaPlaylist.classList.add("playlist-item");

        novaPlaylist.dataset.tipo = "playlist";
        novaPlaylist.dataset.nome = nome.trim();


        novaPlaylist.innerHTML = `
            <div class="capa-playlist capa-favoritas">
                <i class="fa-solid fa-music"
                   style="font-size: 55px; color: white;"></i>
            </div>


            <h3>${nome.trim()}</h3>
            <p>Playlist • Criada por você</p>
        `;


        grade.prepend(novaPlaylist);


        filtroAtual = "todas";


        filtros.forEach(item => {
            item.classList.toggle(
                "ativo",
                item.dataset.filtro === "todas"
            );
        });


        aplicarFiltros();

    }

});