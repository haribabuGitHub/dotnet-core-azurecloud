import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { LobSectionComponent } from './lob-section.component';

describe('LobSectionComponent', () => {
  let component: LobSectionComponent;
  let fixture: ComponentFixture<LobSectionComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ LobSectionComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(LobSectionComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
