# Teste Técnico – Desenvolvedor .NET FGV - Inscrição em Concurso (API)
<hr>

### Objetivo
Desenvolver uma API REST em .NET para gerenciar inscrições de candidatos em concursos. Mais do que a
solução técnica, este teste busca observar como você toma decisões, prioriza e resolve problemas de forma
autônoma diante de um enunciado com pontos propositalmente abertos.

### Instruções Importantes
Não haverá suporte para esclarecer dúvidas durante a execução do teste. Onde o enunciado não detalhar
algo, trate como uma decisão de projeto sob sua responsabilidade — escolha um caminho razoável, siga em
frente e registre no README o que decidiu e por quê. É exatamente esse processo que estamos avaliando.

### Descrição
O sistema deve permitir que um candidato visualize concursos disponíveis, realize uma inscrição, atualize os
dados, exclua uma inscrição e consulte uma inscrição.

Para concluir uma inscrição, o candidato deverá informar obrigatoriamente:
[ ] Nome completo
[ ] CPF
[ ] E-mail
[ ] Data de nascimento

### Regras de Negócio Essenciais
[ ] Inscrição apenas em concursos dentro do período válido
[ ] Não permitir mais de uma inscrição por concurso utilizando o mesmo CPF
[ ] Validações básicas: campos obrigatórios, formato de e-mail e CPF válido

### Endpoints

`[GET] api/concurso`
retorna a lista de concursos cadastrados previamentes na api.

`[POST] api/concurso`
efetua a inscrição de usuário em um concurso.

`
payload:
{ 
	"email": "teste@teste.com",
	"cpf: "1234567891011",
	"nome": "Teste Da Silva",
	"concursoId": 2
}
`

### Como montar a aplicação
Na raiz do projeto existe um `docker-compose.yml`, então basta rodar o comando.
`docker compose up -d --build`

### Observação
O usuário previamente cadastrado é o jonhdoe@email.com com o cpf 28418325038 é o usuário para realizar os testes
