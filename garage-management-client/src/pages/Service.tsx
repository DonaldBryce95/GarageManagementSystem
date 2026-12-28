import { useParams, useNavigate } from "react-router-dom"
import { useEffect, useState, type ChangeEvent } from "react"
import './Service.css'

type Task = {
  registrationNumber: string
  make: string
  model: string
  bookingParts: BookingParts[]
}

type BookingParts = {
  serviceKitPartId: number
  serviceKitId: number
  partId: number
  quantity: number 
  productName: string
  productNumber: string
}

function Service() {

  const { taskId } = useParams()
  const [task, setTask] = useState<Task | null>(null)
  const [taskError, setTaskError] = useState("")
  const [fittedParts, setFittedParts] = useState<number[]>([])

  const navigate = useNavigate()

  useEffect(() => {
    const getTaskDetails = async () => {

      setTaskError("")

      const token = localStorage.getItem("token")
      try 
      {
        const response = await fetch(`http://localhost:5022/api/mechanictasks/${taskId}/details`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        })

        if(!response.ok)
        {
          setTaskError("Unable to get task details.")
          return
        }

        const data = await response.json()

        setTask(data)
      }
      catch 
      {
        setTaskError("Unable to connect to server.")
      }
    }

    getTaskDetails()
  }, [taskId])

  const handleSubmitService = async () => {
    setTaskError("")

    const token = localStorage.getItem("token")

    try 
    {
      const response = await fetch(`http://localhost:5022/api/mechanictasks/${taskId}/complete`, {
        method: "PATCH",
        headers: {
          "Content-Type": "application/json",
          Authorization: `Bearer ${token}`
        },
        body: JSON.stringify({
          fittedPartIds: fittedParts
        })
      })

      if(!response.ok)
      {
        setTaskError("Unable to submit service task.")
        return
      }

      navigate("/mechanictasks")
    }
    catch 
    {
      setTaskError("Unable to connect to server.")
    }
  }
  return (
    <div className="service-page">
      {taskError && <p>{taskError}</p>}
      <div className="service-page-header">
        {task && (
          <div className="vehicle-details">
            <p>Vehicle details</p>
            <p>{task.make} {task.model}</p>
            <p>{task.registrationNumber}</p>
          </div>
        )}
      </div>
      <div className="service-checklist">
        <h2>Service Parts Checklist</h2>
        <p>Tick each box once the part has been fitted.</p>

        {task && task.bookingParts.map(part => (
          <div key={part.partId} className="service-checklist-item">
            <label>
              <input type="checkbox"
                onChange={(e: ChangeEvent<HTMLInputElement>) => {
                  if (e.target.checked) {
                    setFittedParts(prev => [...prev, part.partId])
                  } else {
                    setFittedParts(prev =>
                      prev.filter(id => id !== part.partId)
                    )
                  }
                }}
              />
              <span>{part.productName}</span>
            </label>
            <p>Product number: {part.productNumber}</p>
            <p>Quantity required: {part.quantity}</p>
          </div>
        ))}
        {task &&
          task.bookingParts.length > 0 &&
          task.bookingParts.every(part =>
            fittedParts.includes(part.partId)
          ) && (
            <button
            className="submit-service-button" 
            type="button" 
            onClick={handleSubmitService}>
              Submit Service
            </button>
          )
        }
      </div>
    </div>
  )
}

export default Service