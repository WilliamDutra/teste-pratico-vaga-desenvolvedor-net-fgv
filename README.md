#Teste Técnico – Desenvolvedor .NET FGV - Inscrição em Concurso (API)
<hr>

### Objetivo
Desenvolver uma API REST em .NET para gerenciar inscrições de candidatos em concursos. Mais do que a
solução técnica, este teste busca observar como você toma decisões, prioriza e resolve problemas de forma
autônoma diante de um enunciado com pontos propositalmente abertos.

###Instruções Importantes
Não haverá suporte para esclarecer dúvidas durante a execução do teste. Onde o enunciado não detalhar
algo, trate como uma decisão de projeto sob sua responsabilidade — escolha um caminho razoável, siga em
frente e registre no README o que decidiu e por quê. É exatamente esse processo que estamos avaliando.

###Descrição
O sistema deve permitir que um candidato visualize concursos disponíveis, realize uma inscrição, atualize os
dados, exclua uma inscrição e consulte uma inscrição.

Para concluir uma inscrição, o candidato deverá informar obrigatoriamente:
[ ] Nome completo
[ ] CPF
[ ] E-mail
[ ] Data de nascimento

###Regras de Negócio Essenciais
[ ] Inscrição apenas em concursos dentro do período válido
[ ] Não permitir mais de uma inscrição por concurso utilizando o mesmo CPF
[ ] Validações básicas: campos obrigatórios, formato de e-mail e CPF válido