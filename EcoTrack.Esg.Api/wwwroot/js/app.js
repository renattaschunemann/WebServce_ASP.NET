const state = {
  token: localStorage.getItem('ecotrack_jwt') || null,
  login: localStorage.getItem('ecotrack_login') || null,
  role: localStorage.getItem('ecotrack_role') || null,
  tiposResiduos: [],
  pontosColeta: []
};

function getHeaders(includeAuth = true) {
  const headers = { 'Content-Type': 'application/json' };
  if (includeAuth && state.token) {
    headers['Authorization'] = `Bearer ${state.token}`;
  }
  return headers;
}

function showFeedback(message, type = 'success') {
  const banner = document.getElementById('feedbackBanner');
  banner.className = `feedback-banner ${type}`;
  banner.innerHTML = `
    <span>${message}</span>
    <button class="btn-close" onclick="document.getElementById('feedbackBanner').classList.add('hidden')">✕</button>
  `;
  banner.classList.remove('hidden');
}

function updateAuthUI() {
  const badge = document.getElementById('authStatusBadge');
  const text = document.getElementById('authStatusText');
  const btnLogin = document.getElementById('btnToggleLogin');
  const btnLogout = document.getElementById('btnLogout');

  if (state.token) {
    badge.className = 'auth-badge authenticated';
    text.textContent = `${state.login} (${state.role})`;
    btnLogin.classList.add('hidden');
    btnLogout.classList.remove('hidden');
  } else {
    badge.className = 'auth-badge anon';
    text.textContent = 'Visitante (Leitura & Descarte)';
    btnLogin.classList.remove('hidden');
    btnLogout.classList.add('hidden');
  }
}

function toggleLoginModal() {
  const modal = document.getElementById('loginModal');
  modal.classList.toggle('hidden');
  document.getElementById('loginError').classList.add('hidden');
}

function fillCredentials(email, senha) {
  document.getElementById('loginEmail').value = email;
  document.getElementById('loginSenha').value = senha;
}

async function handleLogin(e) {
  e.preventDefault();
  const login = document.getElementById('loginEmail').value;
  const senha = document.getElementById('loginSenha').value;
  const errBox = document.getElementById('loginError');

  try {
    const res = await fetch('/api/auth/login', {
      method: 'POST',
      headers: getHeaders(false),
      body: JSON.stringify({ login, senha })
    });

    const data = await res.json();
    if (!res.ok) {
      errBox.textContent = data.detail || 'Falha na autenticação.';
      errBox.classList.remove('hidden');
      return;
    }

    state.token = data.token;
    state.login = data.login;
    state.role = data.role;

    localStorage.setItem('ecotrack_jwt', data.token);
    localStorage.setItem('ecotrack_login', data.login);
    localStorage.setItem('ecotrack_role', data.role);

    updateAuthUI();
    toggleLoginModal();
    showFeedback(`Autenticado com sucesso como ${data.login} (Perfil: ${data.role}). Endpoints críticos liberados!`, 'success');
  } catch (err) {
    errBox.textContent = 'Erro ao conectar com o servidor.';
    errBox.classList.remove('hidden');
  }
}

function logout() {
  state.token = null;
  state.login = null;
  state.role = null;
  localStorage.removeItem('ecotrack_jwt');
  localStorage.removeItem('ecotrack_login');
  localStorage.removeItem('ecotrack_role');
  updateAuthUI();
  showFeedback('Sessão JWT encerrada.', 'warning');
}

function switchTab(tabName, btn) {
  document.querySelectorAll('.tab-btn').forEach(b => b.classList.remove('active'));
  btn.classList.add('active');

  document.querySelectorAll('.tab-pane').forEach(p => p.classList.add('hidden'));
  document.getElementById(`tab-${tabName}`).classList.remove('hidden');
}

async function loadDashboard() {
  const res = await fetch('/api/dashboard/indicadores');
  if (!res.ok) return;
  const d = await res.json();

  document.getElementById('kpiConformidade').textContent = `${Number(d.taxaConformidadePercentual).toFixed(2)}%`;
  document.getElementById('kpiCorretos').textContent = `${d.totalDescartesCorretos} corretos`;
  document.getElementById('kpiIncorretos').textContent = `${d.totalDescartesIncorretos} incorretos`;
  document.getElementById('kpiKgDescartados').textContent = `${Number(d.totalKgDescartados).toFixed(2)} kg`;
  document.getElementById('kpiTotalDescartes').textContent = d.totalDescartes;
  document.getElementById('kpiKgColetados').textContent = `${Number(d.totalKgColetados).toFixed(2)} kg`;
  document.getElementById('kpiColetasRealizadas').textContent = d.totalColetasRealizadas;
  document.getElementById('kpiPontosAtivos').textContent = d.pontosAtivos;
  document.getElementById('kpiPontosCheios').textContent = d.pontosCheios;
  document.getElementById('kpiNotifPendentes').textContent = d.notificacoesPendentes;
}

function renderPagination(containerId, pageData, callbackName) {
  const container = document.getElementById(containerId);
  const current = pageData.pageNumber;
  const totalPages = Math.max(1, pageData.totalPages);

  container.innerHTML = `
    <span>Página <strong>${current + 1}</strong> de <strong>${totalPages}</strong> (${pageData.totalElements} registros)</span>
    <div style="display:flex; gap:0.4rem;">
      <button class="btn btn-outline btn-sm" ${pageData.first ? 'disabled' : ''} onclick="${callbackName}(${current - 1})">◀ Anterior</button>
      <button class="btn btn-outline btn-sm" ${pageData.last ? 'disabled' : ''} onclick="${callbackName}(${current + 1})">Próxima ▶</button>
    </div>
  `;
}

async function loadTiposResiduos(page = 0) {
  const res = await fetch(`/api/tipos-residuos?page=${page}&size=10`);
  if (!res.ok) return;
  const data = await res.json();
  state.tiposResiduos = data.content;

  // Populate selects
  const selDescarte = document.getElementById('descarteTipo');
  const selPonto = document.getElementById('pontoTipo');
  const optionsHtml = data.content.map(t => `<option value="${t.id}">${t.nome} (${t.reciclavel === 'S' ? 'Reciclável' : 'Orgânico/Não Reciclável'})</option>`).join('');
  selDescarte.innerHTML = optionsHtml;
  selPonto.innerHTML = optionsHtml;

  const tbody = document.getElementById('residuosTableBody');
  tbody.innerHTML = data.content.map(t => `
    <tr>
      <td>#${t.id}</td>
      <td><strong>${t.nome}</strong></td>
      <td><span class="status-pill status-${t.reciclavel}">${t.reciclavel === 'S' ? 'SIM (Reciclável)' : 'NÃO'}</span></td>
      <td>${t.destinacaoCorreta}</td>
    </tr>
  `).join('');

  renderPagination('residuosPagination', data, 'loadTiposResiduos');
}

async function loadPontos(page = 0) {
  const status = document.getElementById('filtroStatusPonto').value;
  const query = status ? `?status=${status}&page=${page}&size=6` : `?page=${page}&size=6`;
  const res = await fetch(`/api/pontos-coleta${query}`);
  if (!res.ok) return;
  const data = await res.json();

  // Also load all active/full points for the discard dropdown
  const allRes = await fetch('/api/pontos-coleta?page=0&size=50');
  if (allRes.ok) {
    const allData = await allRes.json();
    const selPonto = document.getElementById('descartePonto');
    selPonto.innerHTML = allData.content.map(p =>
      `<option value="${p.id}">${p.nome} [Aceita: ${p.nomeTipoResiduo}] (${p.volumeAtualKg}/${p.capacidadeKg} kg - ${p.status})</option>`
    ).join('');
  }

  const grid = document.getElementById('pontosGrid');
  grid.innerHTML = data.content.map(p => {
    const pct = Math.min(100, Number(p.percentualOcupacao));
    const barClass = p.status === 'CHEIO' || pct >= 80 ? 'full' : pct >= 60 ? 'warn' : '';
    return `
      <div class="ecoponto-card">
        <div class="ecoponto-top">
          <div>
            <div class="ecoponto-title">${p.nome}</div>
            <div class="ecoponto-loc">📍 ${p.localizacao}</div>
          </div>
          <span class="status-pill status-${p.status}">${p.status}</span>
        </div>
        <div style="font-size:0.78rem;">
          Resíduo exclusivo: <strong>${p.nomeTipoResiduo}</strong>
        </div>
        <div class="progress-wrap">
          <div class="progress-bar ${barClass}" style="width: ${pct}%"></div>
        </div>
        <div class="ecoponto-stats">
          <span>Volume: <strong>${Number(p.volumeAtualKg).toFixed(1)} / ${Number(p.capacidadeKg).toFixed(0)} kg</strong> (${pct.toFixed(1)}%)</span>
          <span>Alerta: ${Number(p.limiteAlertaKg).toFixed(0)} kg</span>
        </div>
        <div class="ecoponto-actions">
          <button class="btn btn-outline btn-sm" onclick="solicitarColetaManual(${p.id})">🚛 Solicitar Coleta</button>
        </div>
      </div>
    `;
  }).join('');

  renderPagination('pontosPagination', data, 'loadPontos');
}

async function loadColetas(page = 0) {
  const status = document.getElementById('filtroStatusColeta').value;
  const query = status ? `?status=${status}&page=${page}&size=8` : `?page=${page}&size=8`;
  const res = await fetch(`/api/coletas${query}`);
  if (!res.ok) return;
  const data = await res.json();

  const tbody = document.getElementById('coletasTableBody');
  tbody.innerHTML = data.content.map(c => `
    <tr>
      <td>#${c.id}</td>
      <td><strong>${c.nomePonto}</strong></td>
      <td>${new Date(c.dataSolicitacao).toLocaleString('pt-BR')}</td>
      <td>${c.dataColeta ? new Date(c.dataColeta).toLocaleString('pt-BR') : '—'}</td>
      <td>${c.quantidadeColetadaKg != null ? `${Number(c.quantidadeColetadaKg).toFixed(2)} kg` : 'Pendente'}</td>
      <td><span class="status-pill status-${c.status}">${c.status}</span></td>
      <td>
        ${c.status === 'SOLICITADA' ? `
          <button class="btn btn-primary btn-sm" onclick="concluirColeta(${c.id})">✔ Concluir &amp; Esvaziar</button>
          <button class="btn btn-danger-outline btn-sm" onclick="cancelarColeta(${c.id})">Cancelar</button>
        ` : '<span style="color:var(--text-muted);font-size:0.75rem;">Finalizada</span>'}
      </td>
    </tr>
  `).join('');

  renderPagination('coletasPagination', data, 'loadColetas');
}

async function loadDescartes(page = 0) {
  const correto = document.getElementById('filtroCorretoDescarte').value;
  const query = correto ? `?correto=${correto}&page=${page}&size=8` : `?page=${page}&size=8`;
  const res = await fetch(`/api/descartes${query}`);
  if (!res.ok) return;
  const data = await res.json();

  const tbody = document.getElementById('descartesTableBody');
  tbody.innerHTML = data.content.map(d => `
    <tr>
      <td>#${d.id}</td>
      <td><strong>${d.nomePonto}</strong></td>
      <td>${d.nomeTipoResiduo}</td>
      <td><strong>${Number(d.quantidadeKg).toFixed(2)} kg</strong></td>
      <td>${new Date(d.dataDescarte).toLocaleString('pt-BR')}</td>
      <td>
        <span class="status-pill status-${d.descarteCorreto}">
          ${d.descarteCorreto === 'S' ? '✔ CORRETO (S)' : '⚠ INCORRETO (N)'}
        </span>
      </td>
    </tr>
  `).join('');

  renderPagination('descartesPagination', data, 'loadDescartes');
}

async function loadNotificacoes(page = 0) {
  const status = document.getElementById('filtroStatusNotif').value;
  const query = status ? `?statusEnvio=${status}&page=${page}&size=6` : `?page=${page}&size=6`;
  const res = await fetch(`/api/notificacoes${query}`);
  if (!res.ok) return;
  const data = await res.json();

  const list = document.getElementById('notificacoesList');
  list.innerHTML = data.content.map(n => `
    <div class="notif-item">
      <div>
        <div class="notif-meta">
          <strong>#${n.id} • ${n.tipoNotificacao}</strong> • Ecoponto: ${n.nomePonto} • ${new Date(n.dataCriacao).toLocaleString('pt-BR')}
        </div>
        <div class="notif-msg">${n.mensagem}</div>
      </div>
      <div style="display:flex; align-items:center; gap:0.6rem;">
        <span class="status-pill status-${n.statusEnvio}">${n.statusEnvio}</span>
        ${n.statusEnvio === 'PENDENTE' ? `<button class="btn btn-outline btn-sm" onclick="marcarNotificacaoEnviada(${n.id})">Marcar Enviada</button>` : ''}
      </div>
    </div>
  `).join('');

  renderPagination('notificacoesPagination', data, 'loadNotificacoes');
}

async function handleRegistrarDescarte(e) {
  e.preventDefault();
  const idPonto = Number(document.getElementById('descartePonto').value);
  const idTipoResiduo = Number(document.getElementById('descarteTipo').value);
  const quantidadeKg = Number(document.getElementById('descarteKg').value);
  const box = document.getElementById('descarteResultBox');

  const res = await fetch('/api/descartes', {
    method: 'POST',
    headers: getHeaders(false),
    body: JSON.stringify({ idPonto, idTipoResiduo, quantidadeKg })
  });

  const data = await res.json();
  if (!res.ok) {
    showFeedback(data.detail || 'Erro ao registrar descarte.', 'error');
    return;
  }

  let html = `<div><strong>Descarte #${data.id} registrado!</strong> (${data.quantidadeKg} kg de ${data.nomeTipoResiduo})</div>`;
  if (data.descarteCorreto === 'N') {
    html += `<div style="color:#fcd34d; margin-top:0.4rem;">⚠️ <strong>Feedback Educativo ESG:</strong> ${data.mensagemOrientacao}</div>`;
    showFeedback(data.mensagemOrientacao, 'warning');
  } else {
    showFeedback(`Descarte correto registrado em ${data.nomePonto}!`, 'success');
  }

  if (data.alertaLimiteAtingido) {
    html += `<div style="color:#fca5a5; margin-top:0.4rem;">🚨 <strong>Gatilho Automático Acionado:</strong> Limite de alerta atingido! Ecoponto marcado como CHEIO e Ordem de Coleta Seletiva aberta automaticamente.</div>`;
  }

  box.innerHTML = html;
  box.classList.remove('hidden');
  await refreshAll();
}

async function handleCriarPonto(e) {
  e.preventDefault();
  const payload = {
    nome: document.getElementById('pontoNome').value,
    localizacao: document.getElementById('pontoLocal').value,
    idTipoResiduo: Number(document.getElementById('pontoTipo').value),
    capacidadeKg: Number(document.getElementById('pontoCapacidade').value),
    limiteAlertaKg: Number(document.getElementById('pontoLimite').value)
  };

  const res = await fetch('/api/pontos-coleta', {
    method: 'POST',
    headers: getHeaders(true),
    body: JSON.stringify(payload)
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Acesso negado (401/403): Autentique-se como ADMIN ou OPERADOR no botão do topo para cadastrar ecopontos.', 'error');
    toggleLoginModal();
    return;
  }

  const data = await res.json();
  if (!res.ok) {
    const errors = data.errors ? Object.values(data.errors).flat().join(' ') : data.detail;
    showFeedback(`Erro de Validação: ${errors}`, 'error');
    return;
  }

  document.getElementById('novoPontoForm').reset();
  showFeedback(`Ecoponto '${data.nome}' cadastrado com sucesso!`, 'success');
  await refreshAll();
}

async function handleCriarResiduo(e) {
  e.preventDefault();
  const payload = {
    nome: document.getElementById('residuoNome').value,
    reciclavel: document.getElementById('residuoReciclavel').value,
    destinacaoCorreta: document.getElementById('residuoDestinacao').value
  };

  const res = await fetch('/api/tipos-residuos', {
    method: 'POST',
    headers: getHeaders(true),
    body: JSON.stringify(payload)
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Operação exclusiva para perfil ADMIN. Faça login como ADMIN no topo da página.', 'error');
    toggleLoginModal();
    return;
  }

  const data = await res.json();
  if (!res.ok) {
    showFeedback(data.detail || 'Erro ao cadastrar tipo de resíduo.', 'error');
    return;
  }

  document.getElementById('novoResiduoForm').reset();
  showFeedback(`Tipo de resíduo '${data.nome}' adicionado ao catálogo!`, 'success');
  await loadTiposResiduos(0);
}

async function solicitarColetaManual(idPonto) {
  const res = await fetch('/api/coletas/solicitar', {
    method: 'POST',
    headers: getHeaders(true),
    body: JSON.stringify({ idPonto })
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Autentique-se como ADMIN ou OPERADOR para solicitar coleta manual.', 'error');
    toggleLoginModal();
    return;
  }

  const data = await res.json();
  if (!res.ok) {
    showFeedback(data.detail || 'Não foi possível solicitar a coleta.', 'warning');
    return;
  }

  showFeedback(`Ordem de coleta #${data.id} solicitada para ${data.nomePonto}!`, 'success');
  await refreshAll();
}

async function concluirColeta(idColeta) {
  const res = await fetch(`/api/coletas/${idColeta}/concluir`, {
    method: 'PATCH',
    headers: getHeaders(true),
    body: JSON.stringify({})
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Autentique-se como ADMIN ou OPERADOR para concluir coletas e reativar ecopontos.', 'error');
    toggleLoginModal();
    return;
  }

  const data = await res.json();
  if (!res.ok) {
    showFeedback(data.detail || 'Erro ao concluir coleta.', 'error');
    return;
  }

  showFeedback(`Coleta #${data.id} concluída! ${data.quantidadeColetadaKg} kg recolhidos e ecoponto '${data.nomePonto}' reativado para ATIVO.`, 'success');
  await refreshAll();
}

async function cancelarColeta(idColeta) {
  const res = await fetch(`/api/coletas/${idColeta}/cancelar`, {
    method: 'PATCH',
    headers: getHeaders(true)
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Autentique-se como ADMIN ou OPERADOR para cancelar ordens de coleta.', 'error');
    toggleLoginModal();
    return;
  }

  if (res.ok) {
    showFeedback(`Ordem de coleta #${idColeta} cancelada.`, 'warning');
    await refreshAll();
  }
}

async function marcarNotificacaoEnviada(idNotif) {
  const res = await fetch(`/api/notificacoes/${idNotif}/marcar-enviada`, {
    method: 'PATCH',
    headers: getHeaders(true)
  });

  if (res.status === 401 || res.status === 403) {
    showFeedback('Autentique-se como ADMIN ou OPERADOR para atualizar o status de notificações.', 'error');
    toggleLoginModal();
    return;
  }

  if (res.ok) {
    showFeedback(`Notificação #${idNotif} marcada como ENVIADO.`, 'success');
    await refreshAll();
  }
}

async function refreshAll() {
  await Promise.all([
    loadDashboard(),
    loadTiposResiduos(0),
    loadPontos(0),
    loadColetas(0),
    loadDescartes(0),
    loadNotificacoes(0)
  ]);
}

document.addEventListener('DOMContentLoaded', () => {
  updateAuthUI();
  refreshAll();
});

