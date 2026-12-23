// Envoie le formulaire en affichant la progression.
// Sans JavaScript, le formulaire fonctionne quand même, mais sans la barre.
const form = document.getElementById('upload');
const errors = document.getElementById('errors');
const sending = document.getElementById('sending');
const bar = sending.querySelector('progress');
const status = sending.querySelector('span');
const button = form.querySelector('button');

function stop(message) {
  errors.textContent = message;
  sending.hidden = true;
  button.disabled = false;
}

form.addEventListener('submit', (event) => {
  event.preventDefault();
  errors.textContent = '';

  const file = form.querySelector('input[type=file]').files[0];
  if (file.size > Number(form.dataset.max)) {
    stop('Cette vidéo dépasse 500 Mo.');
    return;
  }

  const request = new XMLHttpRequest();
  request.open('POST', form.action);
  request.upload.onprogress = (e) => {
    const percent = Math.round((e.loaded / e.total) * 100);
    bar.value = percent;
    status.textContent = percent < 100 ? `Envoi en cours : ${percent} %` : 'Enregistrement…';
  };
  request.onload = () => {
    // Après un envoi réussi, le serveur redirige vers la page de la vidéo.
    if (request.status === 200 && request.responseURL !== form.action) {
      location.href = request.responseURL;
      return;
    }
    const page = new DOMParser().parseFromString(request.responseText, 'text/html');
    const text = page.getElementById('errors')?.textContent.trim();
    stop(text || "La vidéo n'a pas été enregistrée. Réessaie.");
  };
  request.onerror = () => stop("L'envoi a été interrompu. Vérifie ta connexion puis réessaie.");

  button.disabled = true;
  bar.value = 0;
  sending.hidden = false;
  request.send(new FormData(form));
});
