package models

import "time"

const (
	CostEnergyElectricity = "electricity"
	CostEnergyWater       = "water"
	CostEnergyGas         = "gas"
	CostEnergyMaterial    = "material"
	CostEnergyLabor       = "labor"
	CostEnergyDowntime    = "downtime"
)

type CostEnergyRecord struct {
	BaseModel

	RecordDate time.Time `gorm:"type:date;not null;index" json:"recordDate"`
	LineID     *uint     `gorm:"index" json:"lineId,omitempty"`
	Category   string    `gorm:"size:40;not null;index" json:"category"`
	Amount     float64   `gorm:"type:numeric(18,2);not null;default:0" json:"amount"`
	Quantity   float64   `gorm:"type:numeric(18,3);not null;default:0" json:"quantity"`
	Minutes    float64   `gorm:"type:numeric(18,2);not null;default:0" json:"minutes"`
	Reason     string    `gorm:"size:150" json:"reason"`

	Line *ProductionLine `gorm:"foreignKey:LineID" json:"line,omitempty"`
}

func (CostEnergyRecord) TableName() string {
	return "cost_energy_records"
}
