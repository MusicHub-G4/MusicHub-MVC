document.querySelectorAll('input[type="file"][data-previa-imagem]').forEach((input) => {
    const previa = document.getElementById(input.dataset.previaImagem);
    let urlImagem;

    input.addEventListener("change", () => {
        if (urlImagem) {
            URL.revokeObjectURL(urlImagem);
        }

        const arquivo = input.files[0];
        urlImagem = arquivo ? URL.createObjectURL(arquivo) : null;
        previa.style.backgroundImage = urlImagem ? `url("${urlImagem}")` : "";
        previa.classList.toggle("previa-imagem", Boolean(urlImagem));
    });
});
