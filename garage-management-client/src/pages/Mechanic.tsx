import { useEffect, useState } from "react"
import './Mechanic.css'

type Mechanic = {
  mechanicId: number
  firstName: string
  lastName: string
  bookings: Booking[]
}

type Booking = {
  bookingId: number
  bookingStatus: BookingStatus
  bookingType: BookingType
  appointmentDate: string
  endDateTime: string 
}

const BookingStatus = {
  Pending: 0,
  Confirmed:  1,
  AwaitingRepair: 2,
  Completed: 3
} as const

type BookingStatus = typeof BookingStatus[keyof typeof BookingStatus]

const BookingType = {
  Service: 0,
  Repair: 1
} as const

const bookingStatusNames = [
  "Pending",
  "Confirmed",
  "Awaiting Repair",
  "Completed"
]

const bookingTypeNames = [
  "Service",
  "Repair"
]

type BookingType = typeof BookingType[keyof typeof BookingType]

function Mechanic() {

  const [mechanics, setMechanics] = useState<Mechanic[]>([])
  const [mechanicError, setMechanicError] = useState("")
  const [taskError, setTaskError] = useState("")
  const [taskMessage, setTaskMessage] = useState("")

  useEffect(() => {
    const getMechanics = async () => {
      setMechanicError("")

      const token = localStorage.getItem("token")

      try
      {
        const response = await fetch(`http://localhost:5022/api/mechanics`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setMechanicError("Unable to get mechanics.")
          return
        }

        const data = await response.json()

        setMechanics(data)
      }
      catch
      {
        setMechanicError("Unable to connect to server.")
      }
    }

    getMechanics()
  }, [])

  const handleSendTask = async (bookingId: number) => {
    setTaskError("")
    setTaskMessage("")

    const token = localStorage.getItem("token")

    if(!bookingId) return

    try 
    {
      const response = await fetch(`http://localhost:5022/api/bookings/${bookingId}/tasks`, {
        method: "POST",
        headers: {
          Authorization: `Bearer ${token}`
        }
      })

      if(!response.ok)
      {
        setTaskError("Unable to send task.")
        return
      }

      setTaskMessage("Task sent successfully.")
    }
    catch 
    {
      setTaskError("Unable to connect to server.")
    }
  }
  return (
    <div className="mechanics-page">
      {mechanicError && <p>{mechanicError}</p>}
      {taskError && <p>{taskError}</p>}
      {taskMessage && <p>{taskMessage}</p>}

      <h1>Mechanics</h1>

      <div className="mechanic-list">
        {mechanics.map(mechanic => (
          <div key={mechanic.mechanicId}>
            <h2>{mechanic.firstName} {mechanic.lastName}</h2>

            <div className="mechanic-bookings">
              {mechanic.bookings.length === 0 ? (
                <p className="no-bookings">No bookings assigned.</p>
              ) : (
                mechanic.bookings.map(booking => (
                  <div className="mechanic-booking" key={booking.bookingId}>
                    <div className="booking-info">
                      <h3>{bookingTypeNames[booking.bookingType]}</h3>
                      <p>
                        {new Date(booking.appointmentDate).toLocaleDateString()}
                      </p>
                      <p>
                        {new Date(booking.appointmentDate).toLocaleTimeString([], {
                          hour: "2-digit",
                          minute: "2-digit"
                        })}
                        {" - "}
                        {new Date(booking.endDateTime).toLocaleTimeString([], {
                          hour: "2-digit",
                          minute: "2-digit"
                        })}
                      </p>
                    </div>

                    <span className={`booking-status status-${booking.bookingStatus}`}>
                      {bookingStatusNames[booking.bookingStatus]}
                    </span>

                    {booking.bookingStatus === BookingStatus.Pending && (
                      <button
                        className="send-task-button"
                        onClick={() => handleSendTask(booking.bookingId)}
                      >
                        Send Task
                      </button>
                    )}
                  </div>
                ))
              )}
            </div>
          </div>
        ))}
      </div>
    </div>
  )
}

export default Mechanic