import { ComponentFixture, TestBed } from '@angular/core/testing';

import { EventConfigSectionComponent } from './event-config-section.component';

describe('EventConfigSectionComponent', () => {
  let component: EventConfigSectionComponent;
  let fixture: ComponentFixture<EventConfigSectionComponent>;

  beforeEach(async () => {
    await TestBed.configureTestingModule({
      declarations: [ EventConfigSectionComponent ]
    })
    .compileComponents();
  });

  beforeEach(() => {
    fixture = TestBed.createComponent(EventConfigSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
