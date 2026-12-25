import { useEffect, useState, type SubmitEvent } from "react"
import { useParams, useNavigate } from "react-router-dom"
import './EditVehicle.css'

type Vehicle = {
  make: string
  model: string
  registrationNumber: string
}

function EditVehicle() {

  const [vehicle, setVehicle] = useState<Vehicle | null>(null)
  const [vehicleError, setVehicleError] = useState("")
  const [saveError, setSaveError] = useState("")
  const [make, setMake] = useState("")
  const [model, setModel] = useState("")
  const [registrationNumber, setRegistrationNumber] = useState("")

  const { vehicleId } = useParams()
  const navigate = useNavigate()

  useEffect(() => {
    const getVehicle = async () => {

      const id = Number(vehicleId)

      const token = localStorage.getItem("token")

      if (!Number.isInteger(id) || id <= 0) {
        setVehicleError("Invalid vehicle ID.")
        return
      }
      try 
      {
        const response = await fetch(`http://localhost:5022/api/vehicles/${id}`, {
          headers: {
            Authorization: `Bearer ${token}`
          }
        }
        )

        if(!response.ok)
        {
          setVehicleError("Unable to get vehicle.")
          return
        }

        const data = await response.json()

        setVehicle(data)

        setMake(data.make)
        setModel(data.model)
        setRegistrationNumber(data.registrationNumber)
      }
      catch 
      {
        setVehicleError("Unable to connect to server.")
      }
    }

    getVehicle()
  }, [vehicleId])

  const handleSubmit = async (e: SubmitEvent<HTMLFormElement>) => {
    e.preventDefault()
    setSaveError("")

    const token = localStorage.getItem("token")

    if(!vehicle) return

    try
    {
      const response = await fetch(`http://localhost:5022/api/vehicles/${vehicleId}`, 
        {
          method: "PUT",
          headers: {
            "Content-Type": "application/json",
            Authorization: `Bearer ${token}`
          },
          body: JSON.stringify({
            make,
            model,
            registrationNumber
          })
        }
      )

      if(!response.ok)
      {
        setSaveError("Unable to update vehicle.")
        return
      }

      navigate(`/vehicles`)
    }
    catch
    {
      setSaveError("Unable to connect to server.")
    }
  }
  return (
    <div className="edit-vehicle-page">
      {vehicleError && <p>{vehicleError}</p>}
      {saveError && <p>{saveError}</p>}

      <h1>Edit Vehicle</h1>

      {vehicle && (
        <form className="edit-vehicle-form" onSubmit={handleSubmit}>
          <div>
            <label htmlFor="make">Make</label>
            <input
              id="make"
              name="make"
              type="text"
              value={make}
              onChange={e => setMake(e.target.value)}
              required
            />
          </div>

          <div>
            <label htmlFor="model">Model</label>
            <input
              id="model"
              name="model"
              type="text"
              value={model}
              onChange={e => setModel(e.target.value)}
              required
            />
          </div>

          <div>
            <label htmlFor="registrationNumber">Registration Number</label>
            <input
              id="registrationNumber"
              name="registrationNumber"
              type="text"
              value={registrationNumber}
              onChange={e => setRegistrationNumber(e.target.value)}
              required
            />
          </div>
          <button type="submit">Save Changes</button>
        </form>
      )}
    </div>
  )
}

export default EditVehicle