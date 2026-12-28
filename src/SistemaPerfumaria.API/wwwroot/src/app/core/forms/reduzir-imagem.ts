/**
 * Reduz a foto no navegador antes do envio: lado maior de até 800 px, JPEG.
 * Assim a foto fica leve (em geral abaixo de 150 KB) e o banco não enche.
 */
export async function reduzirImagem(
  arquivo: File,
  ladoMaximo = 800,
  qualidade = 0.85,
): Promise<Blob> {
  if (!arquivo.type.startsWith('image/')) {
    throw new Error('Escolha um arquivo de imagem (JPG, PNG ou WebP).');
  }

  let figura: ImageBitmap;
  try {
    figura = await createImageBitmap(arquivo);
  } catch {
    throw new Error('Não foi possível ler esta imagem. Use um arquivo JPG, PNG ou WebP.');
  }

  const escala = Math.min(1, ladoMaximo / Math.max(figura.width, figura.height));
  const largura = Math.max(1, Math.round(figura.width * escala));
  const altura = Math.max(1, Math.round(figura.height * escala));

  const tela = document.createElement('canvas');
  tela.width = largura;
  tela.height = altura;

  const contexto = tela.getContext('2d');
  if (!contexto) {
    figura.close();
    throw new Error('Este navegador não consegue preparar a imagem.');
  }

  // Fundo branco: PNG com transparência viraria preto ao virar JPEG.
  contexto.fillStyle = '#ffffff';
  contexto.fillRect(0, 0, largura, altura);
  contexto.drawImage(figura, 0, 0, largura, altura);
  figura.close();

  return new Promise<Blob>((resolver, rejeitar) => {
    tela.toBlob(
      (blob) => (blob ? resolver(blob) : rejeitar(new Error('Não foi possível preparar a imagem.'))),
      'image/jpeg',
      qualidade,
    );
  });
}
