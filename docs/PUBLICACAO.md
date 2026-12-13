# Primeira publicação — checklist do mantenedor

1. Confirme que você tem direitos sobre o código, imagens e temas e autoriza GPL-3.0-only. A licença não é revogável para cópias já distribuídas conforme seus termos. Revise avisos de terceiros, inclusive os fornecidos pelo SDK/runtime e Inno Setup. O SDK WebView2 1.0.3537.50 tem texto BSD de três cláusulas no NuGet; o Runtime é separado. Não publique componentes de terceiros sob GPL por engano.
2. Revise a chave Pix pública de WelcomeSupport.cs, que já faz parte do aplicativo, e confirme que deseja mantê-la no repositório. Nunca inclua dados reais de sessão, config.json, backups, certificados ou tokens. Revise o conteúdo com `git status` e `git diff --cached`.
3. Crie em https://github.com/new um repositório público chamado ZapDuo. Não inicialize com README, licença ou .gitignore (já existem). Copie a URL HTTPS real. Se desejar, comece privado enquanto valida.
4. Abra `ZapDuo.csproj` e preencha `RepositoryUrl` com a URL HTTPS exata do repositório (ou informe `-p:RepositoryUrl=...` no build). O botão GitHub no Sobre só aparece com endereço GitHub válido. Sem isso, o Sobre oferece o site oficial. Não publique links fictícios.
5. No terminal, na raiz do ZIP extraído:

```bash
git init -b main
git add .
git diff --cached --stat
git commit -m "Initial open-source release of ZapDuo 2.5.0"
git remote add origin URL_HTTPS_DO_REPOSITORIO
git push -u origin main
```

6. Confira Actions, licença detectada e Community Standards. Ative Issues, proteção de branch e alertas de dependências se disponíveis. Configure a descrição: `Free open-source Windows app for multiple WhatsApp Web accounts | Smart Memory, split screen and visual privacy` e website `https://zapduo.com.br/`.
7. Compile no Windows e valide sessões, migração, cinco idiomas, Sobre, avisos e instalador. Inspecione os arquivos finais para garantir inclusão da licença e todos os avisos de terceiros aplicáveis, especialmente na edição self-contained. Não publique binários até essa revisão e os testes terminarem.
8. Marque o commit exato com `git tag v2.5.0` e `git push origin v2.5.0`. Crie a Release a partir da tag, anexando os binários testados e o código-fonte correspondente completo (incluindo scripts e instruções de compilação). Mantenha o acesso ao código correspondente junto de cada distribuição, inclusive no site. Se alterar o código depois, crie nova versão/tag; não substitua silenciosamente a fonte correspondente.
9. Publique a landing atualizada junto com a fonte correspondente; o link do site aponta para o ZIP `ZapDuo-2.5.0-Open-Source.zip` na pasta downloads. Se recompilar após preencher RepositoryUrl, regenere o ZIP fonte para que corresponda ao build e substitua a cópia do site. Não confunda o instalador com a fonte.

## Manutenção

Ciclo planejado de melhorias a cada seis meses; correções de segurança podem sair antes. Não prometa datas fixas nem atualização automática. Doações são voluntárias e não restringem direitos GPL.
