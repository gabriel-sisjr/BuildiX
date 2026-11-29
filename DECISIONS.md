# Decisões do projeto

Registro curto das decisões que orientam o cronograma do `ROADMAP.md` (seção 4). Cada entrada diz o que foi decidido, por quê e o que muda no plano. Decisões técnicas posteriores (F2-01) entram neste mesmo arquivo.

Tomadas em 26/11/2026 pelo mantenedor.

## D1. O que a biblioteca é

**Decisão:** opção B. A biblioteca faz queries dinâmicas validadas contra o schema real: introspecção do banco, definição de query serializável, validação e SQL parametrizado. O builder fluente passa a ser a interface programática desse mesmo modelo.

**Por quê:** é o que o projeto já tentava fazer e é o único espaço que nenhuma biblioteca estabelecida ocupa. Como builder fluente genérico (opção A), o projeto concorreria com o SqlKata partindo de trás. A opção C reduziria o esforço, mas dependeria de uma biblioteca com uma única versão estável desde 2022.

**Consequência:** o cronograma segue como está, incluindo a Fase 5 (definição em JSON).

## D2. Nome e ID do pacote

**Decisão:** opção A. O pacote, o assembly e o namespace raiz recebem um nome novo, alinhado à D1. O nome é escolhido no F1-02, entre os candidatos do Apêndice E ou outro livre no nuget.org na data.

**Por quê:** o ID `DynamicQueryBuilder` no nuget.org pertence à Oplog e não pode ser publicado. Manter o nome com um prefixo seria menos trabalho, mas o pacote continuaria confundível com o deles.

**Consequência:** nada foi publicado ainda, então renomear não quebra ninguém. Até o F1-02, a documentação não cita nome novo nenhum.

**Resultado (F1-02, 26/11/2026):** o nome escolhido é **Buildix**, usado como ID do pacote, nome do assembly e namespace raiz.

- Segue o padrão do outro pacote do mantenedor, o Coordix: uma palavra curta, própria, sem `Sql` nem `Query` no nome.
- `QueryForge`, considerado antes, já está ocupado no nuget.org por um builder de LINQ para EF Core. `Buildix` estava livre no índice do nuget.org em 26/11/2026; não houve checagem de marca registrada.
- O repositório no GitHub foi renomeado para `BuildiX` em 29/11/2026, antes de qualquer publicação, então os metadados do pacote e a política de Trusted Publishing já usam o nome final. O site de documentação passou para `gabriel-sisjr.github.io/BuildiX`, e o endereço antigo não redireciona.
- Os nomes de tipos e membros que carregam o nome antigo (`DynamicQueryBuilderModule`, `DynamicQueryBuilderSettings`, `AddDynamicQueryBuilder`) ficam como estão até a reescrita do registro em DI e das configurações (F2-15, F3-09).

## D3. Licença

**Decisão:** opção A, com MIT.

**Por quê:** o objetivo é chegar ao mainstream. A licença permissiva remove a maior barreira de adoção: entre os 1.000 pacotes mais usados do nuget.org fora os da Microsoft, 45% são MIT. A monetização fica para depois, por patrocínio ou módulos pagos.

**Consequência:**

- O F1-03 aplica a decisão: texto integral da MIT em `LICENSE`, selos coerentes no README e licença declarada no pacote.
- Saem o aviso de AGPL e o `COMMERCIAL_LICENSE.md`.
- Não há CLA.

## D4. Gerar SQL ou também executar

**Decisão:** opção A. O núcleo só gera `{ Sql, Parâmetros }`.

**Por quê:** assim o núcleo fica sem dependência de driver. A introspecção fica em pacotes por banco, que recebem a conexão de quem chama. A biblioteca não compete com Dapper e EF Core na execução.

**Consequência:** a execução vira pacote opcional (F6-06). Os itens F2-02, F3-02 e F3-09 seguem esta fronteira.

## D5. Bancos e frameworks

**Decisão:** opção C. É a opção A (PostgreSQL e MySQL até o beta, SQL Server antes da 1.0, `net10.0` e `net8.0`) mais `netstandard2.0` no núcleo.

**Por quê:** alcance máximo para o núcleo, que não depende de driver (D4).

**Consequências:**

- `netstandard2.0` só é viável depois do F2-02, quando o núcleo vira um projeto separado. O F1-05 continua com `net10.0` e `net8.0`.
- O alvo `netstandard2.0` precisa entrar no núcleo novo antes do `0.9.0-rc`, quando a API congela (F6-07). Ele restringe recursos de linguagem e exige polyfills.
- O item sai da lista "Depois da 1.0" (seção 5.3). O custo não está estimado no cronograma.
- `netstandard2.0` vale só para o núcleo. Os pacotes de provedor seguem os alvos dos drivers (F3-02); o Npgsql 11, por exemplo, só tem alvo `net10.0`.

## D6. Modelo de branches e releases

Tomada em 26/11/2026 pelo mantenedor.

**Decisão:** duas branches de longa duração.

- `develop` é a branch padrão e de integração. Toda mudança entra nela por pull request. As pré-versões (`alpha`, `beta`, `rc`) são marcadas com tag em commits da `develop`.
- `main` é a branch de produção e só recebe versões estáveis. Ela avança por fast-forward até o commit da `develop` que vira versão estável, e esse commit recebe a tag estável.
- O site de documentação continua sendo publicado a partir da `develop`.

**Por quê:** com uma única branch de integração, todo PR segue o mesmo caminho e a `develop` já é o que a branch padrão mostra a quem chega ao repositório. A `main` passa a ter um significado só: o último estável. Como ela só avança por fast-forward, nunca recebe commits próprios nem diverge da `develop`.

**Consequência:**

- A `main` fica em `56d2844` (o primeiro commit) até a primeira versão estável, a 1.0 (F8-01). É uma decisão, não um esquecimento: o critério de pronto do F1-01 ("`main` deixa de estar no primeiro commit ou deixa de existir") fica pendente como exceção aceita.
- A versão do pacote vem da tag (F1-08).
- O workflow de release (F1-09) só aceita tag de pré-versão em commit da `develop` e tag estável em commit da `main`.
- CI e CodeQL já rodam nas duas branches. O deploy da documentação continua na `develop` e é revisto junto com a primeira versão estável.
