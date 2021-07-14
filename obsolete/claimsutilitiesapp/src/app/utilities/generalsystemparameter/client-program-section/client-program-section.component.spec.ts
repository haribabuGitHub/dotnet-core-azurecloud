import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ClientProgramSectionComponent } from './client-program-section.component';

describe('ClientProgramSectionComponent', () => {
  let component: ClientProgramSectionComponent;
  let fixture: ComponentFixture<ClientProgramSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ClientProgramSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ClientProgramSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
