import { useEffect, useState } from "react"
import { useNavigate } from "react-router-dom"
import * as signalR from "@microsoft/signalr"
import './MechanicTasks.css'

type Task = {
  mechanicTaskId: number
  mechanicId: number
  bookingId: number
  status: number
  bookingStatus: number
  bookingType: number 
  appointmentDate: string
  registration: string
  make: string
  model: string
}

const taskStatuses = ["Pending", "Accepted", "Rejected", "Completed"]
const bookingStatuses = ["Pending", "Confirmed", "AwaitingRepair", "Completed"]
const bookingTypes = ["Service", "Repair"]

function MechanicTasks() {

  const [tasks, setTasks] = useState<Task[]>([])
  const [taskError, setTasksError] = useState("")
  const [showCompleted, setShowCompleted] = useState(false)

  const navigate = useNavigate()

  const visibleTasks = tasks.filter(task =>
    showCompleted || task.status !== 3
  )

  useEffect(() => {
    const token = localStorage.getItem("token")

    if (!token) {
      setTasksError("You must be logged in to view task details.")
      return
    }
    const getTasks = async () => {
      setTasksError("")
      try 
      {
        const response = await fetch(`/api/mechanictasks`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setTasksError("Unable to get tasks.")
          return
        }

        const data = await response.json()

        setTasks(data)
      }
      catch 
      {
        setTasksError("Unable to connect to server.")
      }
    }

    getTasks()

    const connection = new signalR.HubConnectionBuilder()
      .withUrl("/hubs/mechanic", {
        accessTokenFactory: () => token
      })
      .withAutomaticReconnect()
      .build()

      connection.on("MechanicTaskCreated", () => {
        getTasks()
      })

      connection.start()
        .catch(error => console.error("SignalR connection error:", error))

      return () => {
        connection.stop()
      }
  }, [])

  const handleAcceptTask = async (taskId: number) => {
    setTasksError("")

    if (!Number.isInteger(taskId) || taskId <= 0) return

    const token = localStorage.getItem("token")

    if (!token) {
      setTasksError("You must be logged in to accept task.")
      return
    }

    try 
    {
      const response = await fetch(`/api/mechanictasks/${taskId}/accept`, {
        method: "PATCH",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(!response.ok)
      {
        setTasksError("Unable to accept task.")
        return
      }

      navigate(`/mechanictasks/${taskId}/service`)
    }
    catch 
    {
      setTasksError("Unable to connect to server.")
    }
  }
  return (
    <div className="mechanic-task-page">
      {taskError && <p>{taskError}</p>}

      <h1>Mechanic Tasks</h1>

      <button
        className="completed-toggle-button"
        onClick={() => setShowCompleted(prev => !prev)}
      >
        {showCompleted ? "Hide Completed Tasks" : "Show Completed Tasks"}
      </button>

      <div className="mechanic-task-card">
        {visibleTasks.length === 0 ? (
          <p>No tasks available.</p>
        ) : (
          visibleTasks.map(task => (
            <div key={task.mechanicTaskId}>
              <p>Registration: {task.registration}</p>
              <p>Vehicle: {task.make} {task.model}</p>
              <p>Appointment: {task.appointmentDate}</p>
              <p>Booking Type: {bookingTypes[task.bookingType]}</p>
              <p>Task Status: {taskStatuses[task.status]}</p>
              <p>Booking Status: {bookingStatuses[task.bookingStatus]}</p>

              {task.status === 0 ? (
                <button
                className="accept-task-button" 
                onClick={() => handleAcceptTask(task.mechanicTaskId)}>
                  Accept Task
                </button>
              ) : task.status === 1 ? (
                <button
                className="continue-task-button" 
                onClick={() => navigate(`/mechanictasks/${task.mechanicTaskId}/service`)}>
                  Continue
                </button>
              ) : null}
            </div>
          ))
        )}
      </div>
    </div>

  )
}

export default MechanicTasks