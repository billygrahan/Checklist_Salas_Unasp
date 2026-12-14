# Salas UNASP · Protótipo Android

Protótipo mobile em **.NET MAUI Blazor** para Android, usando as mesmas telas, componentes, navegação e folha de estilos do aplicativo original em `Salas_Unasp_Mobile`.

## Executar

Abra `SalasUnasp.Prototipo.csproj` no Visual Studio com a carga de trabalho .NET MAUI instalada, selecione um emulador ou dispositivo Android e execute. Pela linha de comando, na pasta `Prototipo`:

```bash
dotnet build SalasUnasp.Prototipo.csproj -f net10.0-android
dotnet build SalasUnasp.Prototipo.csproj -t:Run -f net10.0-android
```

O projeto usa .NET 10, MAUI 10.0.20 e o SDK definido no `global.json` compartilhado pelo repositório.

## Acesso de demonstração

- Usuário: `billy`
- Senha: `Admin@123`
- Convite para criar outro usuário: `UNASP2026`

O backend é um serviço falso no próprio app, sem ASP.NET, API externa, banco de dados ou conexão com a rede. As salas iniciais demonstram o cadastro, a consulta, a substituição de todos os dados e a exclusão. Os dados editados ficam em memória enquanto o aplicativo está aberto e voltam ao estado inicial ao encerrar o processo. A sessão de login usa o armazenamento seguro do aparelho até a opção **Sair**.

## Organização

- `Features/Auth`: login, cadastro de demonstração e perfil.
- `Features/Rooms`: entidade, regras de cadastro, repositório em memória e telas de salas.
- `Features/Checklists`: permanece visualmente bloqueada, como na versão atual.
- `Services/DemoBackend.cs`: implementação demonstrativa de autenticação e dados em memória.
- `wwwroot/css/app.css`: identidade visual reutilizada do aplicativo original.
