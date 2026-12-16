using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.Text;

namespace FootballBetting.Models
{
    public class Position
    {
        public Position()
        {
            this.Players = new HashSet<Player>();
        }
        public int PositionId { get; set; }

        [Required]
        [MaxLength(100)]

        public string Name { get; set; }

        public ICollection<Player> Players { get; set; }
    }
}
