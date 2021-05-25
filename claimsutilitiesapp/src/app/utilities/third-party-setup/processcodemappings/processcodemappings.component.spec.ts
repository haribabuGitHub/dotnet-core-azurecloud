import { async, ComponentFixture, TestBed } from '@angular/core/testing';

import { ProcesscodemappingsComponent } from './processcodemappings.component';

describe('ProcesscodemappingsComponent', () => {
  let component: ProcesscodemappingsComponent;
  let fixture: ComponentFixture<ProcesscodemappingsComponent>;

  beforeEach(async(() => {
    TestBed.configureTestingModule({
      declarations: [ ProcesscodemappingsComponent ]
    })
    .compileComponents();
  }));

  beforeEach(() => {
    fixture = TestBed.createComponent(ProcesscodemappingsComponent);
    component = fixture.componentInstance;
    fixture.detectChanges();
  });

  it('should create', () => {
    expect(component).toBeTruthy();
  });
});
