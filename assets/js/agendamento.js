// Clínica Vida+ | Validação do agendamento (Aula 06)
console.log('agendamento.js carregado');

const form = document.querySelector('#form-agendamento');

const nome = document.querySelector('#nome');
const cpf = document.querySelector('#cpf');
const especialidade = document.querySelector('#especialidade');
const data = document.querySelector('#data');
const horario = document.querySelector('#horario');

const avisoCpf = document.querySelector('#aviso-cpf');
const avisoData = document.querySelector('#aviso-data');
const avisoHorario = document.querySelector('#aviso-horario');
const resumo = document.querySelector('#resumo-agendamento');

// Regra 1: CPF com 11 dígitos (pontos e traço são descartados)
function validarCpf(campo, aviso) {
  const digitos = campo.value.replace(/\D/g, '');
  const valido = digitos.length === 11;
  aviso.textContent = valido ? '' : 'O CPF precisa ter 11 dígitos.';
  campo.classList.toggle('campo-invalido', !valido);
  return valido;
}

// Regra 2: a consulta precisa ser em uma data futura
function validarData(campo, aviso) {
  const hoje = new Date();
  hoje.setHours(0, 0, 0, 0);
  const escolhida = new Date(`${campo.value}T00:00:00`);   // evita o fuso UTC
  const valida = escolhida > hoje;
  aviso.textContent = valida ? '' : 'A consulta precisa ser em uma data futura.';
  campo.classList.toggle('campo-invalido', !valida);
  return valida;
}

// Regra 3: horário dentro do expediente, das 07h às 19h
function validarHorario(campo, aviso) {
  const hora = Number(campo.value.split(':')[0]);
  const valida = hora >= 7 && hora < 19;
  aviso.textContent = valida ? '' : 'A Clínica Vida+ atende das 07h às 19h.';
  campo.classList.toggle('campo-invalido', !valida);
  return valida;
}

form.addEventListener('submit', (event) => {
  event.preventDefault();

  // Todas as regras rodam, para o paciente ver todos os erros de uma vez
  const resultados = [
    validarCpf(cpf, avisoCpf),
    validarData(data, avisoData),
    validarHorario(horario, avisoHorario),
  ];

  if (resultados.includes(false)) {
    resumo.classList.add('oculto');
    return;   // alguma regra falhou
  }

  // textContent, e não innerHTML: o que o paciente digitou é texto
  const nomeEspecialidade = especialidade.options[especialidade.selectedIndex].text;
  resumo.textContent =
    `${nome.value} agendou ${nomeEspecialidade} em ${data.value} às ${horario.value}.`;
  resumo.classList.remove('oculto');
});
