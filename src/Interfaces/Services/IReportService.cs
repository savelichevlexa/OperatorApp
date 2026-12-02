using Interfaces.DTO;
using System;
using System.Collections.Generic;

namespace Interfaces.Services
{
    // сервис отчетов
    public interface IReportService
    {
        List<EntityDto> Report1();

        List<EntityDto> Report2(int num1, int num2);
    }
}
