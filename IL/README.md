# Ingeniería Logística

**Álvaro Pérez Ramos** · Grado en Ingeniería Informática · Universidad de La Laguna
Asignatura de 4.º curso · Curso 2025-26

Cuadernos Jupyter con la **formulación matemática y la resolución** de problemas clásicos de optimización logística. Cada cuaderno incluye un supuesto práctico, el modelo (variables, función objetivo y restricciones en LaTeX), la implementación, la resolución y el análisis de resultados.

## Cuadernos

| Cuaderno | Problema | Lenguaje | Solver | Contenido |
|---|---|---|---|---|
| [IL_Asignacion_3dimensional](IL_Asignacion_3dimensional.ipynb) | Asignación tridimensional | Julia + JuMP | HiGHS | Asignar médicos a turnos y especialidades (Hospital San Benito); comparación de las formulaciones **planar** y **axial** |
| [IL_Problema_flujo_máximo_coste_mínimo](IL_Problema_flujo_máximo_coste_mínimo.ipynb) | Flujo máximo a coste mínimo | Julia + JuMP | GLPK | Red de distribución; resolución **en dos etapas** (máximo flujo y luego mínimo coste) y **en una sola etapa** con M grande |
| [IL_TSP_TW](IL_TSP_TW.ipynb) | TSP con ventanas de tiempo | Julia + JuMP | GLPK | TSP clásico (MTZ) → TSPTW → TSPTW con tiempos de servicio, con mapa de la ruta |
| [IL_CVRP](IL_CVRP.ipynb) | Rutas de vehículos con capacidad | Julia + JuMP | GLPK | Flota con capacidad limitada; eliminación dinámica de subtours por **planos de corte** y dibujo de las rutas |
| [IL_CFLP](IL_CFLP.ipynb) | Localización de instalaciones con capacidad | Python + PuLP | CBC | Instancias generadas de 10×3, 60×20 y 300×100 (clientes × instalaciones), con mapa de asignaciones |

GitHub muestra los cuadernos directamente con sus salidas, así que no hace falta ejecutarlos para ver los resultados.

## Ejecución

**Cuadernos en Julia** (probado con Julia 1.11):

```julia
using Pkg
Pkg.add(["IJulia", "JuMP", "GLPK", "HiGHS", "Plots", "Graphs", "Colors"])
```

Cada cuaderno instala en su primera celda los paquetes que necesita.

**Cuaderno en Python (CFLP):**

```bash
pip install jupyter numpy matplotlib pulp
```

Después, `jupyter notebook` y abrir el cuaderno. Las instancias usan semilla fija, así que los resultados son reproducibles.
