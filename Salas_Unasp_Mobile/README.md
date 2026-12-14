# Salas UNASP Mobile

Cliente Android .NET MAUI Blazor Hybrid para autenticação e inventário de salas. O app não contém banco de dados nem credenciais do servidor: ele conversa com a API ASP.NET Core e mantém access/refresh tokens no SecureStorage do Android.

## Estrutura

- `Features/Auth/`: login e perfil do usuário.
- `Features/Rooms/`: modelo, regras de formulário, repositório REST e telas do inventário.
- `Features/Checklists/`: checklist permanece bloqueado nesta versão.
- `Services/`: configuração da URL da API, transporte HTTP e sessão segura.
- `Pages/`: configurações locais de conexão.

## Executar com a API

Configure e inicie o projeto `Salas_Unasp_Web` conforme o guia dele. O endereço inicial foi ajustado para o IP da rede atual informado pelo usuário (`http://10.132.117.93:5000/`). Esse IP muda conforme a rede: ao testar em casa, obtenha o IP local novo do computador e altere-o na tela de login ou em **Configurações**. No emulador Android, use `http://10.0.2.2:5000/`.

Conta seed de demonstração: `billy` / `Admin@123`. Altere a senha em **Perfil** antes de cadastrar informações reais.

O servidor precisa aceitar HTTP para o teste local. Para qualquer uso fora da rede de desenvolvimento, publique a API somente com HTTPS e desative o tráfego HTTP em claro no manifesto Android.
