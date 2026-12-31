// Aplica o tema antes de a página aparecer. Fica em arquivo próprio porque a política de
// segurança do site (vercel.json) não permite código dentro do HTML.
(function () {
  try {
    var salvo = localStorage.getItem('tema');
    var escuro = salvo
      ? salvo === 'escuro'
      : window.matchMedia('(prefers-color-scheme: dark)').matches;
    if (escuro) {
      document.documentElement.setAttribute('data-tema', 'escuro');
    }
  } catch (erro) {}
})();
