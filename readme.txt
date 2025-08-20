Simulador de PLR - CEF

Este projeto é um simulador de Participação nos Lucros e Resultados (PLR) para empregados da Caixa Econômica Federal.
Ele realiza cálculos com base em parâmetros oficiais e estimativas, permitindo ao usuário visualizar o valor aproximado das parcelas de PLR.

Funcionalidades

- Entrada de dados pelo usuário:
  - Nome
  - Remuneração base
  - Percentual de reajuste
- Cálculo da nova remuneração
- Cálculo da PLR:
  - Básica
  - Adicional (FENABAN)
  - Social
  - Total
- Exibição das parcelas:
  - Setembro/2025
  - Março/2026

Fórmulas utilizadas

- **Nova Remuneração** = Remuneração Base × (1 + Percentual de Reajuste / 100)
- **PLR Básica** = 90% da nova remuneração + adicional fixo (limitado ao teto individual)
- **PLR Adicional** = 2,2% do lucro recorrente dividido pelo número de empregados (limitado ao teto adicional)
- **PLR Social** = 4% do lucro recorrente dividido pelo número de empregados
- **PLR Total** = Soma das três parcelas, limitada a 3× a nova remuneração
- **Parcelas** = 54% em setembro, 46% em março

Executar

1. Clone o repositório:
   ```bash
   git clone https://github.com/seuusuario/SimuladorPLR.git
2. Abra o projeto no Visual Studio ou VS Code.
3. Compile e execute o projeto.

SimuladorPLR/
├── Program.cs
├── Empregado.cs
├── Calculadora.cs
├── Relatorio.cs
├── Parametros.cs
├── SimuladorPLR.csproj
└── README.md

Este simulador é extra-oficial e serve apenas como referência.
Os valores reais podem variar conforme decisões internas da empresa e negociações sindicais.
Autor
Desenvolvido por Marco Scott Teixeira.

---

