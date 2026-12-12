document.addEventListener('DOMContentLoaded', () => {
    const formFiltros = document.getElementById('form-filtros-artistas');
    const inputGenero = document.getElementById('input-genero-hidden');
    const selectOrdenar = document.getElementById('select-ordenar');

    // 1. Filtro por Gênero e Favoritos (cliques nos botões .chip-filtro)
    document.querySelectorAll('.chip-filtro').forEach((btn) => {
        btn.addEventListener('click', () => {
            if (inputGenero && formFiltros) {
                inputGenero.value = btn.dataset.genero || 'Todos';
                formFiltros.submit();
            }
        });
    });

    // 2. Ordenação (select #select-ordenar)
    selectOrdenar?.addEventListener('change', () => {
        formFiltros?.submit();
    });

    // 3. Alternar modo Lista (tabela) x Grade
    const viewTabela = document.getElementById('view-tabela');
    const viewGrade = document.getElementById('view-grade');
    const botoesView = document.querySelectorAll('.btn-view');

    function aplicarModo(modo) {
        if (!viewTabela || !viewGrade) return;

        const isGrade = modo === 'grade';
        viewTabela.hidden = isGrade;
        viewGrade.hidden = !isGrade;

        botoesView.forEach((btn) => {
            btn.classList.toggle('ativo', btn.dataset.view === modo);
        });

        localStorage.setItem('artistas_modo', modo);
    }

    botoesView.forEach((btn) => {
        btn.addEventListener('click', () => {
            aplicarModo(btn.dataset.view || 'tabela');
        });
    });

    // Restaura a visualização salva (padrão: 'tabela', conforme o HTML inicial)
    aplicarModo(localStorage.getItem('artistas_modo') || 'tabela');

    // 4. Alternar favorito no banco
    document.querySelectorAll('.btn-favorito').forEach((btn) => {
        btn.addEventListener('click', async () => {
            const idArtista = btn.dataset.id;

            try {
                const resposta = await fetch(`/Artistas/AlternarFavorito?idArtista=${idArtista}`, {
                    method: 'POST'
                });

                if (resposta.status === 401) {
                    alert('Você precisa estar logado para favoritar artistas.');
                    return;
                }

                if (resposta.ok) {
                    const dados = await resposta.json();
                    // Atualiza o ícone tanto na visualização em Lista quanto na Grade
                    document.querySelectorAll(`.btn-favorito[data-id="${idArtista}"]`).forEach((b) => {
                        b.classList.toggle('favoritado', dados.favorito);
                        b.textContent = dados.favorito ? '♥' : '♡';
                    });
                }
            } catch (erro) {
                console.error('Erro ao atualizar favorito:', erro);
            }
        });
    });

    // 5. Botão voltar
    document.getElementById('btn-voltar')?.addEventListener('click', () => {
        window.history.back();
    });
});