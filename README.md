# Gestão Portuária

Aplicação web para cadastrar recursos portuários e acompanhar atracações, cargas e operações. O sistema relaciona os registros pela situação operacional e mantém o histórico de operações concluídas ou canceladas.

## Funcionalidades

- **Berços:** cadastro, situação operacional e histórico de utilização.
- **Embarcações:** cadastro por IMO, dados operacionais e histórico de atracações.
- **Atracações:** agendamento, registro de chegada e saída, cancelamento de previsões e consultas de programação, atracações atuais e histórico.
- **Cargas e empresas:** cadastro e consulta de cargas por tipo e situação; cadastro de empresas e consulta de cargas e operações relacionadas.
- **Funcionários:** cadastro e consultas por cargo, histórico e operações sob responsabilidade.
- **Operações portuárias:** registro com embarcação, atracação, carga e funcionário; início, finalização ou cancelamento conforme a situação; acompanhamento e consulta de produtividade por período.
- **Usuários:** autenticação e autorização com perfis de administrador, operador e consulta.

As validações incluem compatibilidade física e conflitos de horário nas atracações. Um berço interditado não aceita agendamentos, e sua interdição é bloqueada enquanto houver atracações agendadas ou em andamento. Também há verificações para impedir, por exemplo, a saída de embarcações com operações em aberto e o uso de funcionários inativos em novas operações. Em vez de excluir os registros portuários, utilize as opções de situação ou cancelamento disponíveis.

## Tecnologias e organização

- C#, ASP.NET Core MVC e Razor Pages, com .NET 11.
- Entity Framework Core, SQL Server e migrations.
- ASP.NET Core Identity para autenticação e perfis de acesso.
- Bootstrap na interface web.

O projeto web está em `GestãoPortuaria`; os diretórios principais são `Models`, `Controllers`, `Views`, `Services`, `Repositorio`, `Data`, `Migrations` e `Areas\Identity`. A solução está em `GestãoPortuaria.slnx`.

## Pré-requisitos

- SDK .NET 11 compatível com o projeto e Visual Studio com suporte a esse SDK, caso utilize a IDE.
- SQL Server acessível; no Windows, a configuração padrão utiliza o SQL Server LocalDB com autenticação integrada.
- Para aplicar migrations pela linha de comando, a ferramenta `dotnet-ef` compatível com o EF Core 11. Alternativamente, use o Console do Gerenciador de Pacotes do Visual Studio.

## Configuração e execução

Os comandos abaixo usam PowerShell a partir da raiz do repositório.

1. Restaure as dependências:

   ```powershell
   dotnet restore '.\GestãoPortuaria\GestãoPortuaria.csproj'
   ```

2. Configure o banco, se não for usar o LocalDB padrão. No Visual Studio, clique com o botão direito no projeto **GestãoPortuaria** e selecione **Gerenciar Segredos do Usuário**. Exemplo para um SQL Server com autenticação integrada:

   ```json
   {
     "ConnectionStrings": {
       "PortoDbContext": "Server=<servidor>;Database=PortoDbContext;Trusted_Connection=True;TrustServerCertificate=True"
     }
   }
   ```

   Substitua `<servidor>` pelo servidor adequado. Use `TrustServerCertificate=True` somente em um ambiente de desenvolvimento confiável; em produção, configure um certificado validado. A aplicação utiliza a chave **`ConnectionStrings:PortoDbContext`**, não `DefaultConnection`. Os segredos de usuário são carregados no ambiente de desenvolvimento.

3. No mesmo arquivo de segredos, configure o primeiro administrador, substituindo os valores pelos seus:

   ```json
   {
     "AdministradorInicial": {
       "Email": "<email-do-administrador>",
       "Senha": "<senha-forte>"
     }
   }
   ```

   Se também configurar a conexão, mantenha `ConnectionStrings` e `AdministradorInicial` no **mesmo objeto JSON**. Use uma senha de pelo menos 12 caracteres, com maiúsculas, minúsculas, número e símbolo. Se o e-mail já pertencer a uma conta, informe a senha atual dela para promovê-la.

4. Aplique as migrations existentes antes da primeira execução. Se a ferramenta `dotnet-ef` já estiver instalada, confira se sua versão é compatível; caso contrário, instale-a com a versão correspondente ao EF Core do projeto:

   ```powershell
   dotnet tool install --global dotnet-ef --version 11.0.1
   dotnet ef database update --project '.\GestãoPortuaria\GestãoPortuaria.csproj' --startup-project '.\GestãoPortuaria\GestãoPortuaria.csproj' --context PortoDbContext
   ```

   Se `dotnet-ef` já estiver instalada, não execute o comando de instalação; atualize-a se necessário. No Visual Studio, também é possível selecionar **GestãoPortuaria** como projeto padrão no Console do Gerenciador de Pacotes e executar `Update-Database -Context PortoDbContext`.

5. Inicie a aplicação com o perfil HTTPS:

   ```powershell
   dotnet dev-certs https --trust
   dotnet run --project '.\GestãoPortuaria\GestãoPortuaria.csproj' --launch-profile https
   ```

   Acesse `https://localhost:7299`, ou a URL HTTPS informada na inicialização. No Visual Studio, selecione o projeto e o perfil **https** e inicie a depuração. A aprovação do certificado de desenvolvimento pode solicitar confirmação no sistema operacional.

Na inicialização, o Identity cria os perfis. O primeiro administrador só é criado ou promovido se ainda não existir um; as credenciais configuradas não redefinem a senha de um administrador existente. Após entrar e criar os demais usuários, remova `AdministradorInicial` dos segredos de desenvolvimento. Se for necessário alterar uma senha existente, utilize **Minha conta** ou um procedimento administrativo seguro.

## Como usar

1. Entre como administrador e cadastre empresas, funcionários ativos, embarcações e berços.
2. Cadastre uma carga vinculada a uma empresa ativa e agende uma atracação para uma embarcação e um berço disponíveis.
3. Na lista de atracações, registre a chegada. Após a atracação, cadastre uma operação portuária com a carga e o funcionário responsável; utilize **Iniciar** e **Finalizar** para acompanhar a execução.
4. Após concluir ou cancelar as operações em aberto, registre a saída e consulte os históricos e filtros disponíveis nos módulos.

## Perfis e segurança

- **Administrador:** acesso integral aos módulos e cadastro de usuários e perfis.
- **Operador:** acesso às ações de atracações e operações portuárias.
- **Consulta:** acesso às consultas dos módulos, inclusive dados de funcionários. Qualquer visitante pode criar uma conta com esse perfil pelo cadastro público.

O cadastro público não verifica a posse do e-mail e é limitado por endereço de origem e por instância da aplicação. As senhas têm mínimo de 12 caracteres, há bloqueio temporário após cinco tentativas malsucedidas, cookies de autenticação exigem HTTPS e requisições que alteram dados usam validação antifalsificação. Antes de publicar o sistema, avalie a exposição dos dados e configure um serviço real de e-mail para confirmação e recuperação de conta.

Não adicione senhas, cadeias de conexão com credenciais ou chaves aos arquivos versionados. O arquivo `.gitignore` impede a inclusão acidental de diversos arquivos locais, **mas não remove nem protege arquivos já rastreados ou presentes no histórico Git**; `appsettings.json` e `appsettings.Development.json` já são rastreados e não devem receber segredos. Os segredos de usuário não são criptografados e servem apenas para desenvolvimento; em produção use um gerenciador de segredos apropriado. Se alguma credencial tiver sido exposta, revogue-a ou altere-a e avalie a limpeza do histórico com cuidado.

## Licença

Consulte [LICENSE.txt](LICENSE.txt).
