using System;
using System.Collections.Generic;
using System.Text;

namespace SimpleMediator.Domain.DTO;

public record ProductDto(int Id, string Name, decimal Price);
