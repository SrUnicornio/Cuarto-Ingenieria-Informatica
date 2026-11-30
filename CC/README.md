# Complejidad Computacional

**Álvaro Pérez Ramos** · `alu0101574042@ull.edu.es`
Grado en Ingeniería Informática · Universidad de La Laguna · 4.º curso · 2026-27

Prácticas de la asignatura *Complejidad Computacional*: simuladores de modelos de cómputo y funciones recursivas, escritos en **C++17** con diseño orientado a objetos, CMake y baterías de pruebas de errores.

## Prácticas

| # | Práctica | Qué hace | Documentación |
|---|---|---|---|
| P1 | Simulador de autómata con pila | Simula un AP **no determinista** con aceptación por estado final (APf), con traza opcional de la ejecución | [AutomataPila.md](practica_1/AutomataPila.md) |
| P2 | Simulador de Máquina de Turing | Simula una MT **multicinta determinista** (cinta infinita en ambos sentidos, movimientos L/R/S) | [MaquinaTuring.md](practica_2/MaquinaTuring.md) |
| P3 | Funciones primitivas recursivas | Calcula `potencia(x, y)` usando solo `Z`, `S`, `Pᵢⁿ`, composición y recursión primitiva, y cuenta las llamadas | [PotenciaRecursiva.md](practica_3/PotenciaRecursiva.md) |

Cada documento explica el diseño (diagrama de clases), el formato de los ficheros de entrada, las decisiones tomadas y las pruebas.

## Compilación

Todas las prácticas se compilan igual (CMake ≥ 3.10 y un compilador de C++17):

```bash
cd practica_N
cmake -S . -B build
cmake --build build
```

Los ejecutables se generan en `build/bin/`:

| Práctica | Ejecutable | Ejemplo |
|---|---|---|
| P1 | `automata_pila` | `./build/bin/automata_pila -config test/APf/APf-2.txt -trace y` |
| P2 | `maquina_turing` | `./build/bin/maquina_turing -config test/Ejemplo1_MT.txt` |
| P3 | `potencia`, `pruebas_unitarias`, `demostracion` | `./build/bin/potencia -x 2 -y 3` |

Todos admiten `-h` / `--help`.

## Pruebas

- **P1 y P2**: `test/run_error_and_warning_tests.sh` pasa decenas de configuraciones mal formadas (`test/errores/`), avisos y cadenas erróneas, y comprueba que cada una se rechaza con su error.
- **P3**: `test/run_tests.sh` junto con el ejecutable `pruebas_unitarias`.

## Estructura de cada práctica

```
practica_N/
├── include/        Cabeceras (.h), documentadas con Doxygen
├── src/            Implementación (.cc)
├── test/           Ficheros de prueba y scripts
├── doc(s)/         Enunciado y diagramas
└── *.md            Documentación de la práctica
```
