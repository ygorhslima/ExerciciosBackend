# **20 Projetos de Backend com POO (Java ou C#)**

Os exercícios abaixo foram pensados para praticar desenvolvimento backend com **Programação Orientada a Objetos**, utilizando uma arquitetura em camadas.

Todos os projetos devem obrigatoriamente utilizar:

- **Models:** representam as entidades e suas propriedades.
- **DTOs:** controlam os dados recebidos e enviados pela API.
- **Services:** concentram as regras de negócio.
- **Controllers:** recebem as requisições e retornam as respostas.
- **Repositories:** responsáveis pelo acesso e persistência dos dados.
- **POO:** encapsulamento, herança, abstração, interfaces e polimorfismo quando aplicáveis.

Utilize Java com Spring Boot ou C# com ASP.NET Core.

## **Nível 1 — Fundamentos**

### **1. Sistema de Gerenciamento de Drones**

Desenvolva uma API para administrar drones utilizados em operações de entrega.

Funcionalidades:

- Cadastrar drones.
- Listar drones.
- Buscar drone por código.
- Atualizar informações.
- Excluir drones.
- Recarregar bateria.
- Iniciar e finalizar operações de entrega.
- Identificar drones com bateria baixa.

Regras de negócio:

- Um drone não pode iniciar uma entrega com bateria abaixo de 20%.
- Um drone em operação não pode iniciar outra entrega.
- Cada drone possui um limite de capacidade de carga.

### **2. Sistema de Gerenciamento de Equipamentos**

Desenvolva uma API para controlar equipamentos de uma empresa.

Funcionalidades:

- Cadastrar equipamentos.
- Consultar equipamentos.
- Alterar informações.
- Excluir equipamentos.
- Registrar empréstimos.
- Registrar devoluções.
- Consultar equipamentos disponíveis.

Regras:

- Um equipamento emprestado não pode ser emprestado novamente.
- Toda devolução deve registrar uma data.
- Equipamentos danificados não podem ser emprestados.

### **3. Sistema de Agendamento de Salas**

Desenvolva uma API para gerenciar reservas de salas corporativas.

Funcionalidades:

- Cadastrar salas.
- Consultar salas disponíveis.
- Criar reservas.
- Cancelar reservas.
- Consultar reservas por usuário.
- Consultar histórico de reservas.

Regras:

- Uma sala não pode possuir duas reservas no mesmo horário.
- Reservas devem possuir horário de início e término.
- Não é permitido reservar uma sala indisponível.

### **4. Sistema de Controle de Estoque**

Desenvolva uma API para administrar o estoque de uma loja.

Funcionalidades:

- Cadastrar produtos.
- Atualizar produtos.
- Registrar entrada de mercadorias.
- Registrar saída de mercadorias.
- Consultar estoque.
- Listar produtos com estoque baixo.

Regras:

- Não permitir saída maior que a quantidade disponível.
- Toda movimentação deve possuir data e quantidade.
- Produtos devem possuir um estoque mínimo configurável.

### **5. Sistema de Gerenciamento de Cursos**

Desenvolva uma API para administrar cursos e matrículas.

Funcionalidades:

- Cadastrar cursos.
- Cadastrar alunos.
- Matricular alunos.
- Cancelar matrículas.
- Listar alunos de um curso.
- Consultar cursos de um aluno.

Regras:

- Um aluno não pode se matricular duas vezes no mesmo curso.
- Cursos possuem limite de vagas.
- Não permitir matrículas em cursos inativos.

## **Nível 2 — Regras de negócio intermediárias**

### **6. Sistema de Locação de Veículos**

Desenvolva uma API para controlar o aluguel de veículos.

Funcionalidades:

- Cadastrar veículos.
- Cadastrar clientes.
- Realizar locações.
- Finalizar locações.
- Calcular valores.
- Consultar veículos disponíveis.
- Consultar histórico de locações.

Regras:

- Veículos alugados não podem ser alugados novamente.
- O valor depende da quantidade de dias.
- Atrasos devem gerar cobranças adicionais.

### **7. Sistema de Gerenciamento de Pedidos**

Desenvolva uma API para administrar pedidos de uma loja virtual.

Funcionalidades:

- Cadastrar clientes.
- Cadastrar produtos.
- Criar pedidos.
- Adicionar produtos aos pedidos.
- Remover produtos dos pedidos.
- Calcular valor total.
- Atualizar status do pedido.

Regras:

- Pedidos devem possuir pelo menos um produto.
- Não permitir pedidos com produtos sem estoque.
- Um pedido cancelado não pode ser enviado.
- O valor total deve ser calculado automaticamente.

### **8. Sistema de Gestão de Funcionários**

Desenvolva uma API para administrar funcionários de uma empresa.

Funcionalidades:

- Cadastrar funcionários.
- Atualizar salários.
- Registrar promoções.
- Registrar afastamentos.
- Consultar funcionários por departamento.
- Calcular folha salarial.

Regras:

- Cada funcionário pertence a um departamento.
- Funcionários afastados não podem receber determinadas alterações funcionais.
- Diferentes cargos possuem diferentes regras de cálculo salarial.

### **9. Sistema de Gerenciamento de Consultas**

Desenvolva uma API para administrar consultas de uma clínica.

Funcionalidades:

- Cadastrar médicos.
- Cadastrar pacientes.
- Agendar consultas.
- Cancelar consultas.
- Finalizar consultas.
- Consultar agenda médica.

Regras:

- Um médico não pode ter duas consultas no mesmo horário.
- Uma consulta precisa estar associada a um médico e paciente.
- Consultas canceladas não podem ser finalizadas.

### **10. Sistema de Controle Financeiro**

Desenvolva uma API para gerenciar as finanças de usuários.

Funcionalidades:

- Cadastrar usuários.
- Criar contas financeiras.
- Registrar receitas.
- Registrar despesas.
- Transferir valores entre contas.
- Consultar extrato.
- Calcular saldo.

Regras:

- Não permitir transferências com saldo insuficiente.
- Toda movimentação deve possuir descrição e data.
- Transferências devem gerar registros nas duas contas.

## **Nível 3 — POO e arquitetura**

### **11. Sistema de Assinaturas Digitais**

Desenvolva uma API para gerenciar assinaturas de serviços digitais.

Funcionalidades:

- Cadastrar planos.
- Cadastrar clientes.
- Contratar planos.
- Cancelar assinaturas.
- Renovar assinaturas.
- Consultar assinaturas ativas.
- Alterar planos.

Regras:

- Cada plano possui preço e duração.
- Assinaturas vencidas não podem utilizar os serviços.
- Alterações de plano devem respeitar as regras de cobrança.

### **12. Sistema de Gerenciamento de Entregas**

Desenvolva uma API para administrar entregas de encomendas.

Funcionalidades:

- Cadastrar entregadores.
- Cadastrar encomendas.
- Criar entregas.
- Atualizar localização.
- Alterar status.
- Consultar histórico de movimentações.

Regras:

- Uma encomenda não pode ser entregue duas vezes.
- Cada mudança de status deve gerar um histórico.
- Entregas finalizadas não podem ser modificadas.

### **13. Sistema de Gestão de Estacionamento**

Desenvolva uma API para administrar estacionamentos.

Funcionalidades:

- Registrar entrada de veículos.
- Registrar saída de veículos.
- Consultar vagas disponíveis.
- Calcular valores de permanência.
- Consultar histórico.
- Gerenciar diferentes categorias de vagas.

Regras:

- Não permitir entrada quando não houver vagas.
- Cada veículo deve possuir apenas uma permanência aberta.
- O valor depende do tempo estacionado e da categoria do veículo.

### **14. Sistema de Gerenciamento de Biblioteca Digital**

Desenvolva uma API para administrar livros digitais.

Funcionalidades:

- Cadastrar livros.
- Cadastrar usuários.
- Realizar empréstimos digitais.
- Renovar empréstimos.
- Devolver livros.
- Consultar livros disponíveis.

Regras:

- Livros com limite de empréstimos atingido não podem ser emprestados.
- Empréstimos possuem prazo de validade.
- Usuários com empréstimos atrasados não podem realizar novos empréstimos.

### **15. Sistema de Gerenciamento de Seguros**

Desenvolva uma API para administrar contratos de seguros.

Funcionalidades:

- Cadastrar clientes.
- Cadastrar tipos de seguros.
- Criar apólices.
- Cancelar apólices.
- Registrar sinistros.
- Consultar apólices ativas.

Regras:

- Cada seguro possui coberturas específicas.
- Apólices vencidas não permitem abertura de novos sinistros.
- O valor da indenização depende das coberturas contratadas.

## **Nível 4 — Projetos avançados**

### **16. Sistema de Marketplace**

Desenvolva uma API para conectar vendedores e compradores.

Funcionalidades:

- Cadastro de compradores.
- Cadastro de vendedores.
- Cadastro de produtos.
- Criação de pedidos.
- Processamento de pagamentos.
- Avaliação de vendedores.
- Gerenciamento de entregas.

Regras:

- Cada vendedor pode possuir vários produtos.
- Pedidos podem conter produtos de diferentes vendedores.
- Vendedores só podem alterar seus próprios produtos.
- Um pedido só pode ser enviado após confirmação do pagamento.

### **17. Sistema de Gestão de Academias**

Desenvolva uma API para administrar uma academia.

Funcionalidades:

- Cadastrar alunos.
- Cadastrar professores.
- Criar planos.
- Realizar matrículas.
- Criar fichas de treinamento.
- Registrar avaliações físicas.
- Controlar pagamentos.

Regras:

- Alunos com mensalidades vencidas não podem acessar determinados serviços.
- Fichas de treinamento devem possuir exercícios.
- Professores podem acompanhar vários alunos.
- Cada plano possui regras específicas de utilização.

### **18. Sistema de Gestão de Projetos e Tarefas**

Desenvolva uma API para administrar projetos de equipes.

Funcionalidades:

- Cadastrar usuários.
- Criar projetos.
- Adicionar membros.
- Criar tarefas.
- Atribuir responsáveis.
- Definir prioridades.
- Atualizar status.
- Consultar produtividade.

Regras:

- Apenas membros podem receber tarefas de um projeto.
- Tarefas concluídas não podem voltar para pendentes sem uma operação específica.
- Cada tarefa possui prazo e prioridade.
- Toda alteração de status deve gerar histórico.

### **19. Sistema de Gestão Hospitalar**

Desenvolva uma API para administrar operações de um hospital.

Funcionalidades:

- Cadastrar pacientes.
- Cadastrar médicos.
- Gerenciar leitos.
- Registrar internações.
- Registrar altas.
- Agendar procedimentos.
- Consultar histórico médico.

Regras:

- Um leito não pode ser ocupado por dois pacientes.
- Internações precisam possuir um médico responsável.
- Altas devem registrar data e responsável.
- Procedimentos devem respeitar a disponibilidade dos profissionais.

### **20. Sistema de Processamento de Pagamentos**

Desenvolva uma API para simular uma plataforma de pagamentos.

Funcionalidades:

- Cadastrar clientes.
- Cadastrar formas de pagamento.
- Criar transações.
- Processar pagamentos.
- Estornar transações.
- Consultar histórico.
- Gerar relatórios financeiros.

Regras:

- Transações possuem status: pendente, aprovada, recusada ou estornada.
- Uma transação estornada não pode ser estornada novamente.
- Cada forma de pagamento possui uma estratégia de processamento.
- Todas as operações financeiras devem possuir registros de auditoria.

## **Requisitos obrigatórios para os 20 projetos**

Para realmente praticar arquitetura backend, estabeleça estas exigências em todos os exercícios:

| Camada       | Responsabilidade                          |
| ------------ | ----------------------------------------- |
| Models       | Entidades, propriedades e relacionamentos |
| DTOs         | Dados de entrada e saída                  |
| Services     | Regras de negócio e validações            |
| Controllers  | Endpoints e respostas HTTP                |
| Repositories | Persistência e consultas ao banco         |

**Requisitos técnicos adicionais:**

1. Utilizar banco de dados relacional (PostgreSQL ou SQL Server).
2. Implementar operações CRUD quando aplicáveis.
3. Utilizar injeção de dependência.
4. Implementar validação dos dados recebidos.
5. Utilizar tratamento global de exceções.
6. Retornar códigos HTTP adequados.
7. Implementar relacionamentos entre entidades.
8. Separar regras de negócio dos Controllers.
9. Utilizar interfaces sempre que fizer sentido.
10. Documentar a API com Swagger/OpenAPI.