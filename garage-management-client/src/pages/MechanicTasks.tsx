import { useEffect, useState } from "react"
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

  useEffect(() => {
    const getTasks = async () => {
      setTasksError("")

      const token = localStorage.getItem("token")
      try 
      {
        const response = await fetch(`http://localhost:5022/api/mechanictasks`, {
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
  }, [])
  return (
    <div className="mechanic-task-page">
      {taskError && <p>{taskError}</p>}

      <h1>Mechanic Tasks</h1>

      <div className="mechanic-task-card">
        {tasks.map(task => (
          <div key={task.mechanicTaskId}>
            <p>Registration: {task.registration}</p>
            <p>Vehicle: {task.make} {task.model}</p>
            <p>Appointment: {task.appointmentDate}</p>
            <p>Booking Type: {bookingTypes[task.bookingType]}</p>
            <p>Task Status: {taskStatuses[task.status]}</p>
            <p>Booking Status: {bookingStatuses[task.bookingStatus]}</p>
          </div>
        ))}

      </div>
    </div>

  )
}

export default MechanicTasks