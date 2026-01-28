#!/bin/bash

# Script de prueba para la API de Productos
# Asegúrate de que la API esté corriendo antes de ejecutar este script

API_URL="https://localhost:7001/api/productos"

echo "=== Probando API de Productos ==="
echo ""

# 1. Crear un producto
echo "1. Creando producto..."
curl -X POST "$API_URL" \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Laptop Dell XPS 15",
    "precio": 3500000,
    "stock": 10
  }' \
  -k -s | jq '.'

echo ""
sleep 1

# 2. Crear otro producto
echo "2. Creando segundo producto..."
curl -X POST "$API_URL" \
  -H "Content-Type: application/json" \
  -d '{
    "nombre": "Mouse Logitech MX Master",
    "precio": 250000,
    "stock": 25
  }' \
  -k -s | jq '.'

echo ""
sleep 1

# 3. Obtener todos los productos
echo "3. Obteniendo todos los productos..."
curl -X GET "$API_URL" \
  -H "Content-Type: application/json" \
  -k -s | jq '.'

echo ""
sleep 1

# 4. Obtener un producto específico (reemplaza 123456 con un código real)
echo "4. Obteniendo producto específico (código: 123456)..."
curl -X GET "$API_URL/123456" \
  -H "Content-Type: application/json" \
  -k -s | jq '.'

echo ""
sleep 1

# 5. Actualizar un producto
echo "5. Actualizando producto (código: 123456)..."
curl -X PUT "$API_URL/123456" \
  -H "Content-Type: application/json" \
  -d '{
    "precio": 3200000,
    "agregarStock": 5
  }' \
  -k -s | jq '.'

echo ""
sleep 1

# 6. Eliminar un producto
echo "6. Eliminando producto (código: 123456)..."
curl -X DELETE "$API_URL/123456" \
  -H "Content-Type: application/json" \
  -k -s | jq '.'

echo ""
echo "=== Pruebas completadas ==="
