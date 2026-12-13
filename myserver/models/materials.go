package models

type Material struct {
	BaseModel

	MaterialCode      string  `gorm:"column:material_code;size:50;uniqueIndex;not null" json:"materialCode"`
	Name              string  `gorm:"size:100;not null" json:"name"`
	Specification     string  `gorm:"size:100" json:"specification"`
	Unit              string  `gorm:"size:20;not null" json:"unit"`
	Category          string  `gorm:"size:50;index" json:"category"`
	Supplier          string  `gorm:"size:150" json:"supplier"`
	StorageLocation   string  `gorm:"size:80" json:"storageLocation"`
	TotalQuantity     float64 `gorm:"type:numeric(18,3);not null;default:0" json:"totalQuantity"`
	AvailableQuantity float64 `gorm:"type:numeric(18,3);not null;default:0" json:"availableQuantity"`
	ReservedQuantity  float64 `gorm:"type:numeric(18,3);not null;default:0" json:"reservedQuantity"`
	PendingQuantity   float64 `gorm:"type:numeric(18,3);not null;default:0" json:"pendingQuantity"`
	BlockedQuantity   float64 `gorm:"type:numeric(18,3);not null;default:0" json:"blockedQuantity"`
	MinimumStock      float64 `gorm:"type:numeric(18,3);not null;default:0" json:"minimumStock"`
	UnitPrice         float64 `gorm:"type:numeric(18,4);not null;default:0" json:"unitPrice"`
	Enabled           bool    `gorm:"not null;default:true" json:"enabled"`
}

func (Material) TableName() string {
	return "materials"
}
