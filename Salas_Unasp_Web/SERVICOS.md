# Salas UNASP API

API ASP.NET Core 10, SQLite, JWT e Swagger em `/swagger`. A API roda no computador pessoal; o app MAUI acessa o endereço público do computador.

## 1. Preparar configuração e conta inicial

No diretório `Salas_Unasp_Web`, crie secrets locais (não entram no Git):

```sh
dotnet user-secrets init --project SalasUnasp.Api.csproj
dotnet user-secrets set "Jwt:Secret" "$(openssl rand -base64 48)" --project SalasUnasp.Api.csproj
dotnet user-secrets set "Registration:InviteCode" "713971" --project SalasUnasp.Api.csproj
dotnet user-secrets set "Bootstrap:Password" "defina-uma-senha-forte-para-billy" --project SalasUnasp.Api.csproj
```

A conta inicial é `billy`; em ambiente de desenvolvimento sem `Bootstrap:Password`, a senha inicial continua `Admin@123`. Em produção o servidor exige uma senha configurada. Outros colaboradores criam uma conta com o código de convite configurado em `Registration:InviteCode`.

## 2. Testar na rede local

Inicie a API em uma porta local, acessível só pelo próprio computador. A partir deste diretório: 

```sh
dotnet run --project SalasUnasp.Api.csproj --urls http://0.0.0.0:5000
```

Abra `http://localhost:5000/swagger` no computador. O IP informado para esta rede foi `10.132.117.93`, então os aparelhos no mesmo Wi-Fi podem acessar `http://10.132.117.93:5000/swagger`. No app, use `http://10.132.117.93:5000/`. Esse endereço é apenas desta rede corporativa; em casa descubra o IP local novo e atualize o campo Endereço da API. Se o firewall bloquear, permita TCP 5000 apenas na rede privada; não encaminhe essa porta no roteador.

## 3. Publicar com seu computador como servidor

A API deve ficar atrás de um proxy HTTPS. O exemplo [`Caddyfile.example`](Caddyfile.example) encaminha conexões HTTPS do domínio para a API em `127.0.0.1:5000`; Caddy obtém e renova o certificado TLS automaticamente. Troque `api.seu-dominio.example` pelo domínio ou hostname DDNS e instale o arquivo em `/etc/caddy/Caddyfile`.

1. Reserve um IP local para o computador no roteador (reserva DHCP).
2. Configure DNS A/AAAA ou DDNS para apontar seu domínio para o IP público atual do roteador.
3. Encaminhe no roteador as portas TCP 80 e 443 para o IP local do computador. Não encaminhe a porta 5000 para a internet.
4. No firewall do computador, permita entrada TCP nas portas 80 e 443. Instale Caddy e inicie o proxy como serviço. Gere a versão de produção com `dotnet publish SalasUnasp.Api.csproj -c Release -o ./publish`. Instale o exemplo [`salas-unasp-api.service.example`](salas-unasp-api.service.example) como unidade systemd, revise o usuário e o caminho da publicação, e habilite-o para iniciar com o computador.
5. No aplicativo, em **Endereço da API**, salve `https://SEU-DOMINIO/`. Swagger ficará em `https://SEU-DOMINIO/swagger`.

A configuração de produção do serviço deve fornecer `ASPNETCORE_ENVIRONMENT=Production`, `ASPNETCORE_URLS=http://127.0.0.1:5000`, `ConnectionStrings__Default=Data Source=/var/lib/salas-unasp/salas-unasp.db`, `Jwt__Secret`, `Bootstrap__Password` e `Registration__InviteCode`. O serviço systemd de exemplo usa `StateDirectory=salas-unasp`; armazene os valores privados em `/etc/salas-unasp-api.env` com permissões `600`, nunca no repositório.

## 4. Verificar CGNAT e disponibilidade

O encaminhamento direto funciona somente se o provedor entregar ao roteador um IP público alcançável. Compare o endereço WAN exibido no roteador com o IP público mostrado por um site de consulta. Se forem diferentes, ou o endereço WAN estiver em faixa privada/CGNAT, peça ao provedor um IPv4 público. Sem isso, conexões de entrada não chegam ao seu roteador.

O computador precisa permanecer ligado, conectado e sem suspensão; quedas de energia, reinícios e mudanças de rede deixam o aplicativo temporariamente indisponível. Se o provedor bloquear portas ou não fornecer IP público, será necessário um túnel de saída ou VPN; o host da API ainda pode continuar sendo seu computador.

O SQLite é adequado para protótipo e poucos usuários, em uma única instância. Mantenha cópias de segurança periódicas do arquivo `salas-unasp.db`.
