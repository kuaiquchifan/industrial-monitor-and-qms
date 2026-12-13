package models

type User struct {
	BaseModel

	Username     string `gorm:"size:50;uniqueIndex;not null" json:"username"`
	PasswordHash string `gorm:"size:255;not null" json:"-"`
	DisplayName  string `gorm:"size:100;not null" json:"displayName"`
	Role         string `gorm:"size:30;not null;default:operator;index" json:"role"`
	Enabled      bool   `gorm:"not null;default:true" json:"enabled"`
}

func (User) TableName() string {
	return "users"
}
