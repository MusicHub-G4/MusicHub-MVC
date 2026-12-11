document.addEventListener('DOMContentLoaded', () => {
    // 1. filtros
    const filtroGenero = document.getElementById('filtroGenero');
    const filtroOrdem = document.getElementById('filtroOrdem');

    filtroGenero?.addEventListener('change', () => filtroGenero.form?.submit());
    filtroOrdem?.addEventListener('change', () => filtroOrdem.form?.submit());

    // alternar modo grade x lista
    const container = document.getElementById('containerArtistas');
    const btnGrade = document.getElementById('btnGrade');
    const btnLista = document.getElementById('btnLista');

    function aplicarModo(modo) {
        if (!container) return;
        container.classList.toggle('modo-grade', modo === 'grade');
        container.classList.toggle('modo-lista', modo === 'lista');
        btnGrade?.classList.toggle('ativo', modo === 'grade');
        btnLista?.classList.toggle('ativo', modo === 'lista');
        localStorage.setItem('artistas_modo', modo);
    }

    btnGrade?.addEventListener('click', () => aplicarModo('grade'));
    btnLista?.addEventListener('click', () => aplicarModo('lista'));
    aplicarModo(localStorage.getItem('artistas_modo') || 'grade');

    //alternar favorito no banco
    document.querySelectorAll('.btn-favorito').forEach((btn) => {
        btn.addEventListener('click', async () => {
            const idArtista = btn.dataset.id;

            try {
                const resposta = await fetch(`/Artistas/AlternarFavorito?idArtista=${idArtista}`, {
                    method: 'POST'
                });

                if (resposta.ok) {
                    const dados = await resposta.json();
                    btn.classList.toggle('favoritado', dados.favorito);
                    btn.textContent = dados.favorito ? '♥' : '♡';
                }
            } catch (erro) {
                console.error('Erro ao atualizar favorito:', erro);
            }
        });
    });
});