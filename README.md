# GestãoPortuaria

## Acesso e configuração inicial

Aplique as migrations existentes ao banco configurado antes de iniciar a aplicação. O Identity cria os perfis `Administrador`, `Operador` e `Consulta` na inicialização.

### Primeiro administrador no Visual Studio

1. Pare a aplicação, aplique as migrations existentes e, no Gerenciador de Soluções, clique com o botão direito no projeto **GestãoPortuaria** e escolha **Gerenciar Segredos do Usuário**.
2. No arquivo de segredos aberto pelo Visual Studio, informe o e-mail e a senha desejados, substituindo os textos entre sinais de menor e maior:

   ```json
   {
     "AdministradorInicial": {
       "Email": "guigo17ribeiro@gmail.com",
       "Senha": "<17Lg@Guigo2006>"
     }
   }
   ```

3. Use uma senha com pelo menos 12 caracteres, letras maiúsculas e minúsculas, número e símbolo. Se o e-mail já tiver uma conta de consulta, informe a senha atual dessa conta para promovê-la a administrador.
4. Salve os segredos e execute a aplicação no ambiente de desenvolvimento. Entre com essa conta e use **Cadastrar usuários e perfis** para criar administradores e operadores. Depois, remova as credenciais de inicialização do arquivo de segredos.

A inicialização só cria ou promove um administrador quando ainda não existe outro. Se já houver um administrador, as credenciais configuradas não alteram sua conta ou senha. Os segredos de usuário são destinados ao desenvolvimento e não são criptografados; em produção use um provedor de segredos seguro. Nunca coloque credenciais no repositório.

Se a versão anterior criou um administrador com senha padrão, a remoção dessa senha do código **não altera a conta já existente**. Entre pela opção Minha conta e altere imediatamente a senha, ou desabilite a conta por procedimento administrativo seguro antes de disponibilizar o sistema.

Na tela de login, qualquer visitante pode criar uma conta com perfil **Consulta** e acessar os dados de todos os módulos, inclusive dados de funcionários. O administrador também pode criar contas e escolher seus perfis pela opção **Cadastrar usuários e perfis**. Operadores acessam atracações e operações portuárias; usuários de consulta apenas visualizam os módulos; administradores têm acesso integral. As ações são verificadas no servidor, além de ocultadas na interface.

O cadastro público não verifica a posse do e-mail; avalie a exposição dos dados antes de disponibilizar a aplicação e configure um serviço de e-mail real para habilitar confirmação e recuperação de senha. O cadastro público é limitado por endereço de origem e por instância da aplicação. O sistema bloqueia temporariamente a conta após cinco tentativas de login malsucedidas, exige HTTPS para o cookie de autenticação e valida tokens antifalsificação nas requisições que alteram dados. Execute a aplicação usando HTTPS.
