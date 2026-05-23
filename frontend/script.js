const API_URL = 'https://bff-rent-car-local.yellowfield-c0a5d648.eastus.azurecontainerapps.io/api/locacao';

document.getElementById('rentForm').addEventListener('submit', async (e) => {
  e.preventDefault();

  const btn = document.getElementById('submitBtn');
  const toast = document.getElementById('toast');

  const payload = {
    nome: document.getElementById('nome').value,
    email: document.getElementById('email').value,
    modelo: document.getElementById('modelo').value,
    ano: parseInt(document.getElementById('ano').value),
    tempoAluguel: document.getElementById('tempoAluguel').value
  };

  btn.classList.add('loading');
  btn.disabled = true;
  toast.style.display = 'none';

  try {
    const response = await fetch(API_URL, {
      method: 'POST',
      headers: { 'Content-Type': 'application/json' },
      body: JSON.stringify(payload)
    });

    if (response.ok) {
      toast.className = 'toast success';
      toast.innerHTML = '✅ Locação enviada com sucesso! Verifique seu e-mail em breve.';
      toast.style.display = 'block';
      e.target.reset();
    } else {
      throw new Error(`Erro ${response.status}`);
    }
  } catch (err) {
    toast.className = 'toast error';
    toast.innerHTML = `❌ Erro ao enviar: ${err.message}. Verifique sua conexão.`;
    toast.style.display = 'block';
  } finally {
    btn.classList.remove('loading');
    btn.disabled = false;
  }
});
