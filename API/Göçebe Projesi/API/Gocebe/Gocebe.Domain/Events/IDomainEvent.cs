using System;


namespace Gocebe.Domain.Events;

public interface IDomainEvent 


{
    DateTime DateOccurred { get; }                //---Olayin gerceklestigi tarihi ve saati kaydetmek icin kullanilir.


}

