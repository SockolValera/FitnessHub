"""
Конфигурация pytest - автоматически добавляет текущую директорию в PYTHONPATH
"""
import sys
import os

# Добавляем текущую директорию в путь для импортов
current_dir = os.path.dirname(os.path.abspath(__file__))
if current_dir not in sys.path:
    sys.path.insert(0, current_dir)

