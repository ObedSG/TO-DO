import { useState, useEffect } from 'react';
import { createToDo, DeleteToDo, getToDo, UpdateToDo } from './services/To_doService.js';

export function App() {

    const [todos, setTodo] = useState([]);
    const [newTodo, setNewTodos] = useState("");       // campo del formulario
    const [editId, setEditId] = useState(null);        // ID del elemento a editar

    // CARGAR DATOS AL FORMULARIO
    const handleEdit = (todo) => {
        setEditId(todo.id);
        setNewTodos(todo.titulo);   // mostramos el título en el input
    };

    // SUBMIT (crear o editar)
    const handleSubmit = async (e) => {
        e.preventDefault();

        try {
            if (editId === null) {
                // CREAR
                await createToDo({ titulo: newTodo });
            } else {
                // EDITAR
                await UpdateToDo(editId, { titulo: newTodo });
                setEditId(null);  // salimos del modo edición
            }

            setNewTodos("");
            fetchTodos();
        }
        catch (error) {
            console.log("Error al crear/editar tarea:", error);
        }
    };

    const handleToggleCompletado= async (todos) =>{
        try{
            await UpdateToDo(
                todos.id, {
                    titulo: todos.titulo,
                    completado: todos.completado
                }
            );
            fetchTodos();
        }
        catch(error)
        {
            console.log("Error al actualizar completado", error);
        }
    };

    // ELIMINAR
    const handleDelete = async (id) => {
        try {
            await DeleteToDo(id);
            fetchTodos();
        }
        catch (error) {
            console.log("error al eliminar tarea", error);
        }
    };

    // OBTENER LISTA
    const fetchTodos = async () => {
        try {
            const response = await getToDo();
            setTodo(response.data);
        }
        catch (error) {
            console.error("Error al cargar la lista:", error);
        }
    };

    useEffect(() => {
        fetchTodos();
    }, []);

    return (
        <>
            <h1>Lista de tareas</h1>

            <form onSubmit={handleSubmit}>
                <input
                    type='text'
                    placeholder='Nueva tarea'
                    value={newTodo}
                    onChange={(e) => setNewTodos(e.target.value)}
                />

                <button type='submit'>
                    {editId === null ? "Agregar" : "Actualizar"}
                </button>
            </form>

            <hr /><br />

            {todos.length === 0 && <p>No hay tareas</p>}

            {
                todos.map(todo => (
                    <div key={todo.id}>
                        <hr />
                        <div>ID: {todo.id}</div>

                        <p><strong>{todo.titulo}</strong></p>

                        <label>
                            <input type='checkBox' checked= {todos.completado} onChange={() => handleToggleCompletado(todos)}> 
                            </input>
                        </label>

                        <p>Completado: {todo.completado ? 'Sí' : 'No'}</p>

                        <p>Fecha: {new Date(todo.fechaCreacion).toLocaleDateString()}</p>

                        <button onClick={() => handleDelete(todo.id)}>Eliminar</button>
                        <button onClick={() => handleEdit(todo)}>Editar</button>
                    </div>
                ))
            }
        </>
    );
}

export default App;
