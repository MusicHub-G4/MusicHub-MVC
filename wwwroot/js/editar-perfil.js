function previewImagem(input, idImg, idBox) {
            if (input.files && input.files[0]) {
                const reader = new FileReader();
                reader.onload = function (e) {
                    const img = document.getElementById(idImg);
                    img.src = e.target.result;
                    if (idBox) {
                        const box = document.getElementById(idBox);
                        if (box) box.style.display = 'block';
                    }
                };
                reader.readAsDataURL(input.files[0]);
            }
        }